using Microsoft.AspNetCore.Mvc;
using SolaRain.Models;
using SolaRain.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

using Microsoft.AspNetCore.Authorization;

namespace SolaRain.Controllers
{
    [Authorize]
    public class ToolsController : Controller
    {
        private readonly ISolarService _solarService;
        private readonly IWeatherService _weatherService;
        private readonly ICarbonService _carbonService;

        public ToolsController(ISolarService solarService, IWeatherService weatherService, ICarbonService carbonService)
        {
            _solarService = solarService;
            _weatherService = weatherService;
            _carbonService = carbonService;
        }

        // 1. ARAÇLAR ANA SAYFASI
        public IActionResult Index()
        {
            return View();
        }

        // --------------------------------------------------------
        // GÜNEŞ PANELİ ROUTE'LARI
        // --------------------------------------------------------

        public IActionResult SolarSetup()
        {
            return View();
        }

        public IActionResult SolarAnalysis()
        {
            return View();
        }

        // ---- GÜNEŞ PANELİ MEVCUT SİSTEM ANALİZİ (API ile) ----
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> SolarPerformance([FromForm] SolarAnalysisInputModel input)
        {
            // 1. Sayısal Değerleri Ayrıştır
            double pPower = ParseDouble(input.PanelPower, 3.0);
            double tAngle = ParseDouble(input.TiltAngle, 30.0);
            double bVoltage = ParseDouble(input.BatteryVoltage, 24.0);
            double bCapacity = ParseDouble(input.BatteryCapacity, 200.0);
            double dRate = ParseDouble(input.DodRate, 0.80);
            double sEfficiency = ParseDouble(input.SystemEfficiency, 0.75);
            double iEfficiency = ParseDouble(input.InverterEfficiency, 0.90);
            double iIdle = ParseDouble(input.InverterIdle, 0.2);
            double ePrice = ParseDouble(input.ElectricityPrice, 4.5);

            double wFridge = ParseDouble(input.WattFridge, 120);
            double hFridge = ParseDouble(input.HourFridge, 24);
            double wTv = ParseDouble(input.WattTv, 80);
            double hTv = ParseDouble(input.HourTv, 4);
            double wWashing = ParseDouble(input.WattWashing, 1500);
            double hWashing = ParseDouble(input.HourWashing, 1);
            double wAc = ParseDouble(input.WattAc, 900);
            double hAc = ParseDouble(input.HourAc, 5);
            double wLaptop = ParseDouble(input.WattLaptop, 60);
            double hLaptop = ParseDouble(input.HourLaptop, 4);
            double wDishwasher = ParseDouble(input.WattDishwasher, 1200);
            double hDishwasher = ParseDouble(input.HourDishwasher, 1);

            // 2. Koordinatları Ayrıştır
            double lat = 41.0, lon = 28.9; 
            if (!string.IsNullOrEmpty(input.Location) && input.Location.Contains(","))
            {
                var coords = input.Location.Split(',');
                if (coords.Length >= 2)
                {
                    ParseCoord(coords[0], out lat);
                    ParseCoord(coords[1], out lon);
                }
            }

            // 3. API'den Güneş Verilerini Al
            var solarData = await _solarService.GetSolarDataAsync(lat, lon);
            var carbonData = _carbonService.GetCarbonFactor("TR");

            // 4. Aylık Hesaplamalar
            var monthlyProduction = new List<double>();
            var monthlyConsumption = new List<double>();
            var daysPerMonth = new[] { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            // Tüketim: Temel cihazlar (her gün aynı varsayımı ile aylık toplam)
            double dailyBaseConsumptionWh = 0;
            if (input.DeviceFridge) dailyBaseConsumptionWh += (wFridge * hFridge);
            if (input.DeviceTv) dailyBaseConsumptionWh += (wTv * hTv);
            if (input.DeviceWashing) dailyBaseConsumptionWh += (wWashing * hWashing);
            if (input.DeviceAc) dailyBaseConsumptionWh += (wAc * hAc);
            if (input.DeviceLaptop) dailyBaseConsumptionWh += (wLaptop * hLaptop);
            if (input.DeviceDishwasher) dailyBaseConsumptionWh += (wDishwasher * hDishwasher);

            double dailyBaseKwh = dailyBaseConsumptionWh / 1000.0;

            double latRad = lat * Math.PI / 180.0;
            double tiltRad = tAngle * Math.PI / 180.0;
            double tiltFactor = Math.Cos(latRad - tiltRad);
            if (tiltFactor < 0.7) tiltFactor = 0.7;

            for (int i = 0; i < 12; i++)
            {
                // Üretim: GHI * Gün * kWp * Verim * Eğim - İnvertör Kaybı
                double monthProd = pPower * solarData.MonthlyGhi[i] * daysPerMonth[i] * sEfficiency * iEfficiency * tiltFactor - (iIdle * daysPerMonth[i]);
                monthlyProduction.Add(Math.Round(Math.Max(0, monthProd), 1));

                // Tüketim: Mevsimsel farklar eklenebilir ama şu an cihaz bazlı
                monthlyConsumption.Add(Math.Round(dailyBaseKwh * daysPerMonth[i], 1));
            }

            double totalAnnualProduction = monthlyProduction.Sum();
            double totalAnnualConsumption = monthlyConsumption.Sum();

            // 6. Verimlilik ve Karbon
            double efficiencyScore = totalAnnualConsumption > 0 ? (totalAnnualProduction / totalAnnualConsumption) * 100 : 100;
            if (efficiencyScore > 100) efficiencyScore = 100;

            double carbonSavedTons = (totalAnnualProduction * carbonData.CO2PerKWh) / 1000.0;
            double annualSavingsTL = totalAnnualProduction * ePrice;

            var model = new SolarPerformanceViewModel
            {
                LocationName = GetLocationName(input.Location),
                DailyConsumptionKwh = Math.Round(totalAnnualConsumption / 365.0, 2),
                MonthlyConsumptionKwh = Math.Round(totalAnnualConsumption / 12.0, 2),
                DailyProductionKwh = Math.Round(totalAnnualProduction / 365.0, 2),
                MonthlyProductionKwh = Math.Round(totalAnnualProduction / 12.0, 2),
                AnnualProductionKwh = Math.Round(totalAnnualProduction, 1),
                EfficiencyScore = Math.Round(efficiencyScore, 1),
                MonthlySavingsTL = Math.Round(annualSavingsTL / 12.0, 2),
                MaintenanceStatus = efficiencyScore >= 80 ? "Mükemmel" : efficiencyScore >= 50 ? "İyi" : "Kritik",
                CarbonSavedTons = Math.Round(carbonSavedTons, 3),
                MonthlyProduction = monthlyProduction,
                MonthlyConsumption = monthlyConsumption,
                Inputs = input
            };

            return View(model);
        }

        // Güneş Paneli Simülasyon Sonuç Ekranı
        [HttpGet]
        public async Task<IActionResult> SolarSimulation(
            [FromQuery(Name = "location")] string location = "41.0,28.9",
            [FromQuery(Name = "houseType")] string houseType = "mustakil",
            [FromQuery(Name = "climateLoad")] string climateLoad = "normal",
            [FromQuery(Name = "monthly-kwh")] string monthlyKwh = "250",
            [FromQuery(Name = "monthly-bill")] string monthlyBill = "850",
            [FromQuery(Name = "seasonDiff")] string seasonDiff = "yok",
            [FromQuery(Name = "roofType")] string roofType = "egimli",
            [FromQuery(Name = "roof-area")] string roofArea = "40",
            [FromQuery(Name = "roofDirection")] string roofDirection = "guney",
            [FromQuery(Name = "tiltAngle")] string tiltAngle = "30",
            [FromQuery(Name = "systemType")] string systemType = "on-grid",
            [FromQuery(Name = "goal")] string goal = "azaltmak",
            [FromQuery(Name = "budget")] string budget = "0")
        {
            // 1. Sayısal Değerleri Ayrıştır
            double mKwh = ParseDouble(monthlyKwh, 250.0);
            double mBill = ParseDouble(monthlyBill, 850.0);
            double rArea = ParseDouble(roofArea, 40.0);
            double tAngle = ParseDouble(tiltAngle, 30.0);
            double bgt = ParseDouble(budget, 0.0);

            // 2. Koordinatları Ayrıştır
            double lat = 41.0, lon = 28.9;
            if (!string.IsNullOrEmpty(location) && location.Contains(","))
            {
                var coords = location.Split(',');
                if (coords.Length >= 2)
                {
                    ParseCoord(coords[0], out lat);
                    ParseCoord(coords[1], out lon);
                }
            }

            // 3. API Verilerini Al
            var solarData = await _solarService.GetSolarDataAsync(lat, lon);
            var carbonData = _carbonService.GetCarbonFactor("TR");

            // 4. Verimlilik ve Kayıp Ayarları
            double panelEfficiency = 0.20; // %20 standart panel verimi
            double systemLoss = 0.85;      // %15 genel sistem kaybı

            if (systemType == "off-grid") systemLoss *= 0.80; // Akü/Şarj kontrol kayıpları
            else if (systemType == "hybrid") systemLoss *= 0.88;

            if (climateLoad == "karli") panelEfficiency *= 0.85;
            else if (climateLoad == "ruzgarli") systemLoss *= 0.95;

            // Eğim Faktörü
            double latRad = lat * Math.PI / 180.0;
            double tiltRad = tAngle * Math.PI / 180.0;
            double tiltFactor = Math.Cos(latRad - tiltRad);
            if (tiltFactor < 0.7) tiltFactor = 0.7;

            // Yön Faktörü
            if (roofDirection == "dogu-bati") systemLoss *= 0.82;
            else if (roofDirection == "kuzey") systemLoss *= 0.55;
            else if (roofDirection == "guneydogu") systemLoss *= 0.94;

            // 5. Üretim Hesaplamaları
            double totalKwp = rArea * panelEfficiency;
            
            var monthlyProductionList = new List<double>();
            var monthlyConsumptionList = new List<double>();
            int[] daysPerMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            for (int i = 0; i < 12; i++)
            {
                double monthProd = solarData.MonthlyGhi[i] * daysPerMonth[i] * totalKwp * systemLoss * tiltFactor;
                monthlyProductionList.Add(Math.Round(Math.Max(0, monthProd), 0));
                
                double monthCons = mKwh;
                if (seasonDiff == "yaz" && (i >= 5 && i <= 8)) monthCons *= 1.35;
                else if (seasonDiff == "kis" && (i >= 10 || i <= 1)) monthCons *= 1.45;
                
                monthlyConsumptionList.Add(Math.Round(monthCons, 0));
            }

            double totalAnnualProduction = monthlyProductionList.Sum();
            double totalAnnualConsumption = monthlyConsumptionList.Sum();

            // 6. Ekonomik Göstergeler
            double independence = totalAnnualConsumption > 0 ? (totalAnnualProduction / totalAnnualConsumption) * 100 : 0;
            if (independence > 100) independence = 100;

            double estimatedCost = totalKwp * 38000; // kWp başına güncel maliyet tahmini
            double unitPrice = mKwh > 0 ? mBill / mKwh : 4.5;
            double annualSavings = Math.Min(totalAnnualProduction * unitPrice, mBill * 12);
            double roiYears = annualSavings > 0 ? estimatedCost / annualSavings : 0;
            double net25Years = (annualSavings * 25) - estimatedCost;

            double carbonSavedTons = (totalAnnualProduction * carbonData.CO2PerKWh) / 1000.0;
            int treesSaved = (int)(carbonSavedTons * 20);

            var model = new SolarSimulationViewModel
            {
                LocationName = GetLocationName(location),
                EnergyIndependence = Math.Round(independence, 1),
                DailyAverageProduction = Math.Round(totalAnnualProduction / 365.0, 1),
                SystemLifeSpan = 25,
                EstimatedCost = Math.Round(estimatedCost, 0),
                AnnualSavings = Math.Round(annualSavings, 2),
                RoiYears = Math.Round(roiYears, 1),
                NetEarnings25Years = Math.Round(net25Years, 2),
                CarbonSavedTons = Math.Round(carbonSavedTons, 2),
                TreesSaved = treesSaved,
                MonthlyProduction = monthlyProductionList,
                MonthlyConsumption = monthlyConsumptionList
            };

            return View(model);
        }

        // --------------------------------------------------------
        // YAĞMUR SUYU ROUTE'LARI
        // --------------------------------------------------------

        public IActionResult RainSetup()
        {
            return View();
        }

        public IActionResult RainAnalysis()
        {
            return View();
        }

        // ---- YAĞMUR SUYU MEVCUT SİSTEM ANALİZİ (API ile) ----
        [HttpGet]
        public async Task<IActionResult> RainPerformance(
            string location = "41.0,28.9",
            string roofArea = "80",
            string roofMaterial = "0.85",
            string tankCapacity = "2000",
            string firstFlush = "20",
            string roofType = "egimli",
            string pollutionRisk = "az",
            string tankLocation = "yeralti",
            string pumpPower = "800",
            string pumpEfficiency = "yeni",
            string waterPrice = "30.0",
            bool useGarden = false, string gardenArea = "0", string gardenFreq = "0",
            bool useToilet = false, string toiletPeople = "0", string toiletType = "tasarruflu",
            bool useWashing = false, string washingFreq = "0", string washingType = "45",
            bool useCleaning = false, string cleaningFreq = "0", string cleaningLiter = "0")
        {
            // 1. Sayısal Değerleri Kültür Bağımsız Ayrıştır
            double rArea = ParseDouble(roofArea, 80.0);
            double rMaterial = ParseDouble(roofMaterial, 0.85);
            double tCapacity = ParseDouble(tankCapacity, 2000.0);
            double fFlush = ParseDouble(firstFlush, 20.0);
            double pPower = ParseDouble(pumpPower, 800.0);
            double wPrice = ParseDouble(waterPrice, 30.0);

            double gArea = ParseDouble(gardenArea, 0);
            double gFreq = ParseDouble(gardenFreq, 0);
            double tPeople = ParseDouble(toiletPeople, 0);
            double wFreq = ParseDouble(washingFreq, 0);
            double wType = ParseDouble(washingType, 45.0);
            double cFreq = ParseDouble(cleaningFreq, 0);
            double cLiter = ParseDouble(cleaningLiter, 0);

            // 1. Koordinatları Ayrıştır
            double lat = 41.0, lon = 28.9;
            if (!string.IsNullOrEmpty(location) && location.Contains(","))
            {
                var coords = location.Split(',');
                if (coords.Length >= 2)
                {
                    ParseCoord(coords[0], out lat);
                    ParseCoord(coords[1], out lon);
                }
            }

            // 2. API'den Gerçek Yağış Verisi Al
            var weatherData = await _weatherService.GetWeatherDataAsync(lat, lon);
            var carbonData = _carbonService.GetCarbonFactor("TR");

            // --- Hasat Katsayısı Ayarlaması ---
            double currentRoofMaterial = rMaterial;
            if (roofType == "duz") currentRoofMaterial *= 0.9;

            // --- Dinamik Yağış Olayı Tahmini (Yıllık yağışın her 6mm'si bir olay gibi düşünülür) ---
            double estimatedRainEvents = Math.Max(40, Math.Min(120, weatherData.AnnualRainfall / 6.0));
            double currentFirstFlush = fFlush;
            if (pollutionRisk == "cok") currentFirstFlush *= 1.5;
            double firstFlushLossPerYear = currentFirstFlush * estimatedRainEvents;

            // --- Hasat hesabı ---
            double annualHarvestLiters = (weatherData.AnnualRainfall * rArea * currentRoofMaterial) - firstFlushLossPerYear;
            if (annualHarvestLiters < 0) annualHarvestLiters = 0;

            // --- Aylık Hasat ve Tüketim Dağılımı ---
            var monthlyHarvest = new List<double>();
            var monthlyConsumption = new List<double>();
            double firstFlushLossPerMonth = firstFlushLossPerYear / 12.0;

            // Tüketim Sezonluk Ağırlıklar
            double[] gardenWeights = { 0.0, 0.0, 0.0, 0.1, 0.2, 0.4, 0.6, 0.6, 0.4, 0.2, 0.0, 0.0 };
            double gardenWeightSum = gardenWeights.Sum();
            
            double annualGardenCons = useGarden ? gArea * gFreq * 10 * 30 : 0; // 30 hafta sulama sezonu varsayımı
            double sifonLitre = toiletType == "eski" ? 9.0 : 4.5;
            double annualOtherCons = 0;
            if (useToilet) annualOtherCons += tPeople * sifonLitre * 5 * 365;
            if (useWashing) annualOtherCons += wFreq * wType * 52;
            if (useCleaning) annualOtherCons += cFreq * 12 * cLiter;

            double monthlyOtherCons = annualOtherCons / 12.0;

            for (int i = 0; i < 12; i++)
            {
                // Aylık Hasat (Dinamik)
                double mRain = weatherData.MonthlyRainfall[i];
                double mHarvest = (mRain * rArea * currentRoofMaterial) - (mRain > 0 ? firstFlushLossPerMonth : 0);
                monthlyHarvest.Add(Math.Round(Math.Max(0, mHarvest), 0));

                // Aylık Tüketim (Dinamik)
                double mCons = monthlyOtherCons;
                if (annualGardenCons > 0 && gardenWeightSum > 0)
                {
                    mCons += (annualGardenCons * gardenWeights[i]) / gardenWeightSum;
                }
                monthlyConsumption.Add(Math.Round(mCons, 0));
            }

            double totalAnnualConsumption = monthlyConsumption.Sum();
            double totalAnnualHarvest = monthlyHarvest.Sum();

            // --- Skor ve Tasarruf ---
            double efficiencyScore = totalAnnualConsumption > 0 ? (totalAnnualHarvest / totalAnnualConsumption) * 100 : 100;
            if (efficiencyScore > 100) efficiencyScore = 100;

            double annualSavingsTL = (totalAnnualHarvest / 1000.0) * wPrice;
            double dailyConsumption = totalAnnualConsumption / 365.0;
            int droughtDays = dailyConsumption > 0 ? (int)(tCapacity / dailyConsumption) : 99;
            
            // Su arıtma ve pompalama için CO2 tasarrufu (0.376 kWh/m3 ortalama enerji)
            double carbonSavedTons = ((totalAnnualHarvest / 1000.0) * 0.376 * carbonData.CO2PerKWh) / 1000.0;

            var model = new RainPerformanceViewModel
            {
                LocationName = GetLocationName(location),
                AnnualHarvestLiters = Math.Round(totalAnnualHarvest, 0),
                AnnualConsumptionLiters = Math.Round(totalAnnualConsumption, 0),
                AnnualSavingsTL = Math.Round(annualSavingsTL, 2),
                EfficiencyScore = Math.Round(efficiencyScore, 1),
                DroughtDays = droughtDays,
                CarbonSavedTons = Math.Round(carbonSavedTons, 3),
                MonthlyHarvest = monthlyHarvest,
                MonthlyConsumption = monthlyConsumption
            };

            return View(model);
        }

        // ToolsController.cs içine eklenecek RainSimulation action'ı
        // Mevcut RainSimulation() metodunun YERİNE bu kodu koyun.

        [HttpGet]
        public async Task<IActionResult> RainSimulation(
            [FromQuery] string location = "41.0,28.9",
            [FromQuery] string houseType = "mustakil",
            [FromQuery] string roofType = "egimli",
            [FromQuery] double roofArea = 100,
            [FromQuery] double roofMaterial = 0.85,
            [FromQuery] string pollutionRisk = "az",
            [FromQuery] double tankCapacity = 3000,
            [FromQuery] string tankLocation = "yerustu",
            [FromQuery] double firstFlush = 20,
            [FromQuery] double waterPrice = 30.0,
            [FromQuery] int peopleCount = 4,
            [FromQuery] bool useGarden = false, [FromQuery] double gardenArea = 0, [FromQuery] double gardenFreq = 3,
            [FromQuery] bool useToilet = false, [FromQuery] string toiletType = "tasarruflu",
            [FromQuery] bool useWashing = false, [FromQuery] double washingFreq = 3,
            [FromQuery] bool useCleaning = false, [FromQuery] double cleaningFreq = 2, [FromQuery] double cleaningLiter = 100,
            [FromQuery] string systemExpectation = "uzun-vadeli",
            [FromQuery] string plumbingIntegration = "evet",
            [FromQuery] string filterLevel = "orta",
            [FromQuery] string roiImportance = "onemli",
            [FromQuery] double budget = 0,
            [FromQuery] bool extraSensor = false,
            [FromQuery] bool extraSolar = false)
        {
            // --- Koordinat parse ---
            double lat = 41.0, lon = 28.9;
            var coords = location.Split(',');
            if (coords.Length >= 2)
            {
                double.TryParse(coords[0], System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out lat);
                double.TryParse(coords[1], System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out lon);
            }

            // --- API'den gerçek yağış verisi ---
            var weatherData = await _weatherService.GetWeatherDataAsync(lat, lon);
            var carbonData = _carbonService.GetCarbonFactor("TR");

            // --- Hasat Katsayısı Ayarlaması ---
            double currentRoofMaterial = roofMaterial;
            if (roofType == "duz") currentRoofMaterial *= 0.9;

            // --- Dinamik Yağış Olayı Tahmini ---
            double estimatedRainEvents = Math.Max(40, Math.Min(120, weatherData.AnnualRainfall / 6.0));
            double pollutionMultiplier = pollutionRisk == "cok" ? 1.5 : 1.0;
            double firstFlushLossPerYear = firstFlush * estimatedRainEvents * pollutionMultiplier;

            // --- Aylık hasat ve tüketim hesabı ---
            var monthlyHarvest = new List<double>();
            var monthlyConsumption = new List<double>();

            double[] gardenWeightsSim = { 0.0, 0.0, 0.0, 0.1, 0.2, 0.4, 0.6, 0.6, 0.4, 0.2, 0.0, 0.0 };
            double gardenWeightSumSim = gardenWeightsSim.Sum();

            double annualGardenCons = useGarden ? gardenArea * gardenFreq * 10 * 30 : 0;
            double sifonLitreVal = toiletType == "eski" ? 9.0 : 4.5;
            double annualOtherCons = 0;
            if (useToilet) annualOtherCons += peopleCount * sifonLitreVal * 5 * 365;
            if (useWashing) annualOtherCons += washingFreq * 45 * 52;
            if (useCleaning) annualOtherCons += cleaningFreq * 12 * cleaningLiter;

            double monthlyOther = annualOtherCons / 12.0;

            for (int i = 0; i < 12; i++)
            {
                double monthRain = weatherData.MonthlyRainfall[i];
                double harvest = (monthRain * roofArea * currentRoofMaterial) - (monthRain > 0 ? (firstFlushLossPerYear / 12.0) : 0);
                monthlyHarvest.Add(Math.Round(Math.Max(0, harvest), 0));

                double mCons = monthlyOther;
                if (annualGardenCons > 0 && gardenWeightSumSim > 0)
                {
                    mCons += (annualGardenCons * gardenWeightsSim[i]) / gardenWeightSumSim;
                }
                monthlyConsumption.Add(Math.Round(mCons, 0));
            }

            double totalAnnualHarvest = monthlyHarvest.Sum();
            double totalAnnualConsumption = monthlyConsumption.Sum();

            // --- Ekonomik ve çevre hesapları ---
            double annualSavingsTL = (totalAnnualHarvest / 1000.0) * waterPrice;
            double efficiencyScore = totalAnnualConsumption > 0
                ? Math.Min((totalAnnualHarvest / totalAnnualConsumption) * 100, 100)
                : 100;
            double dailyConsumption = totalAnnualConsumption / 365.0;
            int droughtDays = dailyConsumption > 0 ? (int)(tankCapacity / dailyConsumption) : 99;
            double carbonSavedTons = ((totalAnnualHarvest / 1000.0) * 0.376 * carbonData.CO2PerKWh) / 1000.0;
            int treesEquivalent = (int)(carbonSavedTons * 20);

            // --- ROI hesabı ---
            double installCost = tankCapacity * 15.0;
            double roiYears = annualSavingsTL > 0 ? installCost / annualSavingsTL : 0;

            var model = new SolaRain.Models.RainSimulationViewModel
            {
                LocationName = GetLocationName(location),
                AnnualHarvestLiters = Math.Round(totalAnnualHarvest),
                AnnualSavingsTL = Math.Round(annualSavingsTL, 2),
                DroughtDays = droughtDays,
                RoiYears = Math.Round(roiYears, 1),
                MonthlyHarvest = monthlyHarvest,
                MonthlyConsumption = monthlyConsumption,
                CarbonSavedTons = Math.Round(carbonSavedTons, 3),
                TreesEquivalent = treesEquivalent,
                EfficiencyScore = Math.Round(efficiencyScore, 1),
                AnnualConsumptionLiters = Math.Round(totalAnnualConsumption, 0),
                RoofAreaM2 = roofArea,
                TankCapacityL = tankCapacity,
                PeopleCount = peopleCount,
                AnnualRainfallMm = Math.Round(weatherData.AnnualRainfall, 1)
            };

            return View(model);
        }


        // Mevcut Güneş Paneli Verimlilik Analizi (Performance sayfasına yönlendiren form sayfası)
        public IActionResult SolarPerformancePage()
        {
            return View("SolarPerformance");
        }

        // Mevcut Yağmur Suyu Toplama Verimlilik Analizi (Performance sayfasına yönlendiren form sayfası)
        public IActionResult RainPerformancePage()
        {
            return View("RainPerformance");
        }
        public IActionResult DownloadReport(SolarPerformanceViewModel model)
{
    // PDF dokümanı oluşturma
    var reportBytes = Document.Create(container =>
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(1, Unit.Centimetre);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(12));

            // Başlık Bölümü
            page.Header().Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("SolaRain Teknik Analiz Raporu").FontSize(20).SemiBold().FontColor(Colors.Green.Medium);
                    col.Item().Text($"{DateTime.Now:dd/MM/yyyy}").FontSize(10);
                });
            });

            // İçerik Bölümü
            page.Content().PaddingVertical(1, Unit.Centimetre).Column(x =>
            {
                x.Spacing(20);
                x.Item().Text("Sistem Performans Özeti").FontSize(16).SemiBold();

                x.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });

                    table.Cell().Text("Tüketimi Karşılama Oranı:");
                    table.Cell().Text($"%{model.EfficiencyScore}").Bold();

                    table.Cell().Text("Yıllık Tahmini Üretim:");
                    table.Cell().Text($"{Math.Round(model.MonthlyProductionKwh * 12, 1)} kWh").Bold();

                    table.Cell().Text("Günlük Ortalama Tüketim:");
                    table.Cell().Text($"{model.DailyConsumptionKwh} kWh").Bold();

                    table.Cell().Text("Bakım Durumu:");
                    table.Cell().Text(model.MaintenanceStatus).Bold();
                });

                x.Item().PaddingTop(20).Text(container =>
                {
                    container.Span("Çevresel Etki: ").Bold();
                    container.Span($"Bu sistem yılda {model.CarbonSavedTons} ton CO2 salınımını engelleyerek yaklaşık {Math.Round(model.CarbonSavedTons * 20)} ağacın görevini üstlenmektedir.");
                });
            });

            page.Footer().AlignCenter().Text(x =>
            {
                x.Span("Sayfa ");
                x.CurrentPageNumber();
            });
        });
    }).GeneratePdf();

    string fileName = $"SolaRain_Rapor_{DateTime.Now:yyyyMMdd}.pdf";
    return File(reportBytes, "application/pdf", fileName);
}
        private double ParseDouble(string val, double defaultValue)
        {
            if (string.IsNullOrEmpty(val)) return defaultValue;
            
            // Hem nokta hem de virgül ayırıcıyı desteklemek için (Kesin çözüm)
            val = val.Replace(",", ".");
            
            if (double.TryParse(val, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }
            return defaultValue;
        }

        private void ParseCoord(string val, out double result)
        {
            result = 0;
            if (string.IsNullOrEmpty(val)) return;
            val = val.Replace(",", ".");
            double.TryParse(val, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out result);
        }

        private string GetLocationName(string location)
        {
            return location switch
            {
                "41.0,28.9" => "Marmara - İstanbul",
                "40.1,29.0" => "Marmara - Bursa",
                "39.9,32.8" => "İç Anadolu - Ankara",
                "38.4,27.1" => "Ege - İzmir",
                "36.8,30.7" => "Akdeniz - Antalya",
                "37.0,35.3" => "Akdeniz - Adana",
                "41.0,39.7" => "Karadeniz - Trabzon",
                "41.3,36.3" => "Karadeniz - Samsun",
                "39.7,43.1" => "Doğu Anadolu - Erzurum",
                "37.7,36.9" => "Güneydoğu - Gaziantep",
                "37.0,37.3" => "Güneydoğu - Kahramanmaraş",
                "38.3,27.1" => "Ege - Manisa",
                "39.7,30.5" => "İç Anadolu - Eskişehir",
                _ => "Özel Konum"
            };
        }
    }
}