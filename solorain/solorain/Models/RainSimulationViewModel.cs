namespace SolaRain.Models
{
    public class RainSimulationViewModel
    {
        public string LocationName { get; set; } = "Bilinmiyor";
        // --- Özet Kartlar ---
        public double AnnualHarvestLiters { get; set; }
        public double AnnualSavingsTL { get; set; }
        public int DroughtDays { get; set; }
        public double RoiYears { get; set; }

        // --- Grafik ---
        public List<double> MonthlyHarvest { get; set; } = new List<double>();
        public List<double> MonthlyConsumption { get; set; } = new List<double>();

        // --- Çevre ---
        public double CarbonSavedTons { get; set; }
        public int TreesEquivalent { get; set; }

        // --- Uzman Değerlendirmesi ---
        public double EfficiencyScore { get; set; }
        public double AnnualConsumptionLiters { get; set; }

        // --- Kullanıcı Input Özeti (sayfada göstermek için) ---
        public double RoofAreaM2 { get; set; }
        public double TankCapacityL { get; set; }
        public int PeopleCount { get; set; }
        public double AnnualRainfallMm { get; set; }
    }
}
