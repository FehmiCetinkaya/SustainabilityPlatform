namespace SolaRain.Models
{
    public class SimulationResultViewModel
    {
        // Güneş Paneli İçin
        public double AnnualProduction { get; set; }
        public double AnnualSavings { get; set; }
        public double RoiYears { get; set; }
        public double CarbonSaved { get; set; }
        public List<double> MonthlyProduction { get; set; } = new List<double>();

        // Yağmur Hasadı İçin
        public double AnnualHarvest { get; set; }
        public List<double> MonthlyHarvest { get; set; } = new List<double>();
    }
}