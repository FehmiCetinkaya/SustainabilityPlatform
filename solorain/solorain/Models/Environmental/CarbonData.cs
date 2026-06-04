namespace SolaRain.Models.Environmental
{
    public class CarbonData
    {
        /// <summary>
        /// Karbon emisyon faktörü (kg CO₂ / kWh)
        /// Türkiye: ~0.42, Avrupa ort.: ~0.30, Global default: 0.45
        /// </summary>
        public double CO2PerKWh { get; set; }

        /// <summary>
        /// Verinin alındığı ülke/bölge kodu (ör. "TR", "EU", "DEFAULT")
        /// </summary>
        public string CountryCode { get; set; } = string.Empty;
    }
}
