using System.Text.Json;
using SolaRain.Models.Environmental;

namespace SolaRain.Services
{
    public class SolarService : ISolarService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<SolarService> _logger;

        private const double FallbackAnnualGhi = 1400.0;
        private const string NasaPowerBaseUrl = "https://power.larc.nasa.gov/api/temporal/climatology/point";

        public SolarService(IHttpClientFactory httpClientFactory, ILogger<SolarService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<SolarData> GetSolarDataAsync(double latitude, double longitude)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("NasaPower");
                
                // Bazı API'ler User-Agent bekleyebilir
                if (!client.DefaultRequestHeaders.Contains("User-Agent"))
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "SolaRain/1.0 (Sustainable Energy Analysis Tool)");
                }

                var url = $"{NasaPowerBaseUrl}" +
                          $"?parameters=ALLSKY_SFC_SW_DWN" +
                          $"&community=RE" +
                          $"&longitude={longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                          $"&latitude={latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                          $"&format=JSON";

                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("NASA POWER API başarısız oldu. StatusCode: {StatusCode}. Mevsimsel fallback kullanılıyor.", response.StatusCode);
                    return BuildFallback(latitude);
                }

                var json = await response.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("properties", out var properties) ||
                    !properties.TryGetProperty("parameter", out var parameter))
                {
                    _logger.LogWarning("NASA POWER API yanıtı beklenen formatta değil. Mevsimsel fallback kullanılıyor.");
                    return BuildFallback(latitude);
                }

                // Parametreyi bul (Case-insensitive)
                JsonElement ghiElement = default;
                bool found = false;
                foreach (var prop in parameter.EnumerateObject())
                {
                    if (prop.Name.Equals("ALLSKY_SFC_SW_DWN", StringComparison.OrdinalIgnoreCase))
                    {
                        ghiElement = prop.Value;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    _logger.LogWarning("NASA POWER API yanıtında 'ALLSKY_SFC_SW_DWN' bulunamadı. Fallback kullanılıyor.");
                    return BuildFallback(latitude);
                }

                var monthShortNames = new[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };
                var daysPerMonth = new[] { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                var monthlyGhi = new List<double>(12);
                double totalAnnualGhi = 0.0;

                for (int i = 0; i < 12; i++)
                {
                    double dailyAvg = -1;
                    if (ghiElement.TryGetProperty(monthShortNames[i], out var mVal1))
                        dailyAvg = mVal1.GetDouble();
                    else if (ghiElement.TryGetProperty((i + 1).ToString(), out var mVal2))
                        dailyAvg = mVal2.GetDouble();

                    if (dailyAvg >= 0)
                    {
                        monthlyGhi.Add(Math.Round(dailyAvg, 2));
                        totalAnnualGhi += dailyAvg * daysPerMonth[i];
                    }
                    else
                    {
                        double[] weights = { 0.45, 0.65, 1.0, 1.35, 1.65, 1.85, 1.95, 1.75, 1.45, 1.0, 0.65, 0.45 };
                        double val = (FallbackAnnualGhi / 365.0) * (weights[i] / weights.Average());
                        monthlyGhi.Add(Math.Round(val, 2));
                        totalAnnualGhi += val * daysPerMonth[i];
                    }
                }

                var monthlySunshineHours = monthlyGhi
                    .Select(ghi => Math.Round(ghi / 0.2, 2))
                    .ToList();

                return new SolarData
                {
                    MonthlyGhi = monthlyGhi,
                    AnnualGhi = Math.Round(totalAnnualGhi, 2),
                    MonthlySunshineHours = monthlySunshineHours
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SolarService beklenmeyen hata. Mevsimsel fallback kullanılıyor.");
                return BuildFallback(0); // Hata durumunda nötr enlem
            }
        }

        private static SolarData BuildFallback(double latitude)
        {
            double[] seasonalWeights = { 0.45, 0.65, 1.0, 1.35, 1.65, 1.85, 1.95, 1.75, 1.45, 1.0, 0.65, 0.45 };
            // Türkiye için enlem bazlı kaba GHI tahmini (Güney daha yüksek)
            // 36 derece (Antalya) -> ~1650, 42 derece (Sinop) -> ~1250
            double estimatedAnnualGhi = 1400.0 + (39.0 - latitude) * 60.0;
            if (estimatedAnnualGhi < 1100) estimatedAnnualGhi = 1100;
            if (estimatedAnnualGhi > 1800) estimatedAnnualGhi = 1800;

            double weightAvg = seasonalWeights.Average();
            double dailyAvgBase = estimatedAnnualGhi / 365.0;

            var monthlyGhi = seasonalWeights
                .Select(w => Math.Round(dailyAvgBase * (w / weightAvg), 2))
                .ToList();

            var monthlySunshineHours = monthlyGhi
                .Select(ghi => Math.Round(ghi / 0.2, 2))
                .ToList();

            return new SolarData
            {
                MonthlyGhi = monthlyGhi,
                AnnualGhi = Math.Round(estimatedAnnualGhi, 2),
                MonthlySunshineHours = monthlySunshineHours
            };
        }
    }
}
