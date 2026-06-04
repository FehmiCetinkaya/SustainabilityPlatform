namespace SolaRain.Models
{
    public class SolarPerformanceViewModel
    {
        public string LocationName { get; set; } = "Bilinmiyor";
        public double DailyConsumptionKwh { get; set; }
        public double MonthlyConsumptionKwh { get; set; }
        public double DailyProductionKwh { get; set; }
        public double MonthlyProductionKwh { get; set; }
        public double AnnualProductionKwh { get; set; }
        public double EfficiencyScore { get; set; }
        public string MaintenanceStatus { get; set; } = string.Empty;
        public double CarbonSavedTons { get; set; }
        public double MonthlySavingsTL { get; set; }
        
        // Grafik için aylık veriler
        public List<double> MonthlyProduction { get; set; } = new List<double>();
        public List<double> MonthlyConsumption { get; set; } = new List<double>();
        public SolarAnalysisInputModel? Inputs { get; set; }
    }

    public class RainPerformanceViewModel
    {
        public string LocationName { get; set; } = "Bilinmiyor";
        public double AnnualHarvestLiters { get; set; }
        public double AnnualConsumptionLiters { get; set; }
        public double AnnualSavingsTL { get; set; }
        public double EfficiencyScore { get; set; }
        public int DroughtDays { get; set; }
        public double CarbonSavedTons { get; set; }

        // Grafik için aylık veriler
        public List<double> MonthlyHarvest { get; set; } = new List<double>();
        public List<double> MonthlyConsumption { get; set; } = new List<double>();
    }
}