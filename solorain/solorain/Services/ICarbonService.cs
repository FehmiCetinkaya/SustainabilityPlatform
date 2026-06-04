using SolaRain.Models.Environmental;

namespace SolaRain.Services
{
    public interface ICarbonService
    {
        /// <summary>
        /// Ülke koduna göre kg CO₂/kWh emisyon faktörü döner.
        /// Bilinmeyen ülkeler için global default (0.45) kullanılır.
        /// </summary>
        CarbonData GetCarbonFactor(string countryCode);
    }
}
