namespace SolaRain.Models.Environmental
{
    public class WeatherData
    {
        /// <summary>
        /// Aylık yağış miktarı (mm) — 12 elemanlı liste, indeks 0 = Ocak
        /// </summary>
        public List<double> MonthlyRainfall { get; set; } = new List<double>();

        /// <summary>
        /// Yıllık toplam yağış (mm)
        /// </summary>
        public double AnnualRainfall { get; set; }
    }
}
