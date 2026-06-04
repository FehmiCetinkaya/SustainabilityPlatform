using SolaRain.Models.Environmental;

namespace SolaRain.Services
{
    public interface ISolarService
    {
        /// <summary>
        /// Verilen koordinatlar için NASA POWER API'den aylık ve yıllık GHI verisi getirir.
        /// API başarısız olursa fallback değerler döner (AnnualGhi=1400, aylık eşit dağıtım).
        /// </summary>
        Task<SolarData> GetSolarDataAsync(double latitude, double longitude);
    }
}
