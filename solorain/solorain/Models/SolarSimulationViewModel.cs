namespace SolaRain.Models
{
    public class SolarSimulationViewModel
    {
        public string LocationName { get; set; } = "Bilinmiyor";
        public double EnergyIndependence { get; set; }
        public double DailyAverageProduction { get; set; }
        public int SystemLifeSpan { get; set; }
        public double EstimatedCost { get; set; }
        public double AnnualSavings { get; set; }
        public double RoiYears { get; set; }
        public double NetEarnings25Years { get; set; }
        public double CarbonSavedTons { get; set; }
        public int TreesSaved { get; set; }

        public List<double> MonthlyProduction { get; set; } = new List<double>();
        public List<double> MonthlyConsumption { get; set; } = new List<double>();
    }
}