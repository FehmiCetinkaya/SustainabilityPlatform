using System.Text.Json;
using SolaRain.Models.Environmental;

namespace SolaRain.Services
{
    /// <summary>
    /// Yağış verisini Open-Meteo Climate API üzerinden getirir.
    /// Open-Meteo tamamen ücretsizdir, API anahtarı gerektirmez.
    /// Endpoint: https://climate-api.open-meteo.com/v1/climate
    /// Model: ERA5 (1950–2022 iklim veritabanı)
    /// </summary>
    public class WeatherService : IWeatherService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<WeatherService> _logger;

        private const double FallbackAnnualRainfall = 600.0;
        private const string NasaPowerBaseUrl = "https://power.larc.nasa.gov/api/temporal/climatology/point";

        public WeatherService(IHttpClientFactory httpClientFactory, ILogger<WeatherService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<WeatherData> GetWeatherDataAsync(double latitude, double longitude)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("NasaPower");

                // Bazı API'ler User-Agent bekleyebilir
                if (!client.DefaultRequestHeaders.Contains("User-Agent"))
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "SolaRain/1.0 (Sustainable Energy Analysis Tool)");
                }

                // NASA Power Climatology: PRECTOTCORR (Precipitation Corrected)
                var url = $"{NasaPowerBaseUrl}" +
                          $"?parameters=PRECTOTCORR" +
                          $"&community=RE" +
                          $"&longitude={longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                          $"&latitude={latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                          $"&format=JSON";

                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("NASA Power API (Rain) başarısız oldu. StatusCode: {StatusCode}. Mevsimsel fallback kullanılıyor.", response.StatusCode);
                    return BuildFallback();
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("properties", out var properties) ||
                    !properties.TryGetProperty("parameter", out var parameter) ||
                    !parameter.TryGetProperty("PRECTOTCORR", out var rainElement))
                {
                    _logger.LogWarning("NASA Power API (Rain) yanıtı beklenen formatta değil. Fallback değerler kullanılıyor.");
                    return BuildFallback();
                }

                var monthKeys = new[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };
                var daysPerMonth = new[] { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                var monthlyRainfall = new List<double>(12);

                for (int i = 0; i < monthKeys.Length; i++)
                {
                    if (rainElement.TryGetProperty(monthKeys[i], out var monthVal) &&
                        monthVal.ValueKind == JsonValueKind.Number)
                    {
                        // NASA POWER: mm/day -> aylık toplam mm
                        double dailyAvg = monthVal.GetDouble();
                        monthlyRainfall.Add(Math.Round(dailyAvg * daysPerMonth[i], 2));
                    }
                    else
                    {
                        monthlyRainfall.Add(Math.Round(FallbackAnnualRainfall / 12.0, 2));
                    }
                }

                double annualRainfall = Math.Round(monthlyRainfall.Sum(), 2);

                return new WeatherData
                {
                    MonthlyRainfall = monthlyRainfall,
                    AnnualRainfall = annualRainfall
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "WeatherService (NASA Power) beklenmeyen hata. Fallback değerler kullanılıyor.");
                return BuildFallback();
            }
        }

        private static WeatherData BuildFallback()
        {
            // Türkiye için tipik aylık yağış dağılım katsayıları
            double[] seasonalWeights = { 1.4, 1.2, 1.1, 0.9, 0.7, 0.4, 0.2, 0.2, 0.6, 1.0, 1.2, 1.3 };
            double weightSum = seasonalWeights.Sum();

            var monthlyRainfall = new List<double>();
            foreach (var weight in seasonalWeights)
            {
                double monthVal = (FallbackAnnualRainfall * weight) / weightSum;
                monthlyRainfall.Add(Math.Round(monthVal, 2));
            }

            return new WeatherData
            {
                MonthlyRainfall = monthlyRainfall,
                AnnualRainfall = FallbackAnnualRainfall
            };
        }
    }
}
