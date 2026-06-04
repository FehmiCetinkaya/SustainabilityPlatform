using SolaRain.Models.Environmental;

namespace SolaRain.Services
{
    public interface IWeatherService
    {
        /// <summary>
        /// Verilen koordinatlar için aylık ve yıllık yağış verisini getirir.
        /// API başarısız olursa fallback değerler döner (AnnualRainfall=500, aylık eşit dağıtım).
        /// </summary>
        Task<WeatherData> GetWeatherDataAsync(double latitude, double longitude);
    }
}
