namespace SolaRain.Models.Environmental
{
    public class SolarData
    {
        /// <summary>
        /// Aylık GHI değerleri (kWh/m²/gün) — 12 elemanlı liste, indeks 0 = Ocak
        /// </summary>
        public List<double> MonthlyGhi { get; set; } = new List<double>();

        /// <summary>
        /// Yıllık toplam GHI (kWh/m²/yıl)
        /// </summary>
        public double AnnualGhi { get; set; }

        /// <summary>
        /// Aylık ortalama güneşlenme süresi (saat/gün) — simülasyon için opsiyonel
        /// İndeks 0 = Ocak
        /// </summary>
        public List<double>? MonthlySunshineHours { get; set; }
    }
}
