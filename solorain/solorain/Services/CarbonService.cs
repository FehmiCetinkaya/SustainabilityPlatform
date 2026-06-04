using SolaRain.Models.Environmental;

namespace SolaRain.Services
{
    public class CarbonService : ICarbonService
    {
        private const double GlobalDefault = 0.45;

        /// <summary>
        /// Ülke kodu → kg CO₂/kWh emisyon faktörü haritası.
        /// Kaynak: IEA 2023 Electricity & Heat için ülke emisyon yoğunlukları.
        /// </summary>
        private static readonly Dictionary<string, double> EmissionFactors =
            new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            {
                // Türkiye ve çevre ülkeler
                { "TR", 0.42 },   // Türkiye
                { "GR", 0.39 },   // Yunanistan
                { "BG", 0.40 },   // Bulgaristan
                { "RO", 0.27 },   // Romanya
                { "UA", 0.17 },   // Ukrayna
                { "RU", 0.35 },   // Rusya
                { "AZ", 0.49 },   // Azerbaycan
                { "GE", 0.08 },   // Gürcistan
                { "AM", 0.20 },   // Ermenistan
                { "IQ", 0.55 },   // Irak
                { "IR", 0.52 },   // İran
                { "SY", 0.57 },   // Suriye

                // Avrupa Birliği (seçili ülkeler)
                { "DE", 0.38 },   // Almanya
                { "FR", 0.06 },   // Fransa (nükleer ağırlıklı)
                { "IT", 0.29 },   // İtalya
                { "ES", 0.19 },   // İspanya
                { "PL", 0.72 },   // Polonya (kömür ağırlıklı)
                { "NL", 0.29 },   // Hollanda
                { "BE", 0.14 },   // Belçika
                { "AT", 0.09 },   // Avusturya
                { "CH", 0.03 },   // İsviçre
                { "SE", 0.01 },   // İsveç
                { "NO", 0.01 },   // Norveç
                { "DK", 0.15 },   // Danimarka
                { "FI", 0.07 },   // Finlandiya
                { "PT", 0.15 },   // Portekiz
                { "HU", 0.22 },   // Macaristan
                { "CZ", 0.46 },   // Çekya
                { "EU", 0.30 },   // Avrupa ortalama

                // Kuzey Amerika
                { "US", 0.39 },   // ABD
                { "CA", 0.13 },   // Kanada
                { "MX", 0.44 },   // Meksika

                // Asya & Pasifik
                { "CN", 0.58 },   // Çin
                { "JP", 0.47 },   // Japonya
                { "KR", 0.42 },   // Güney Kore
                { "IN", 0.71 },   // Hindistan
                { "AU", 0.55 },   // Avustralya

                // Orta Doğu & Afrika
                { "SA", 0.71 },   // Suudi Arabistan
                { "AE", 0.40 },   // BAE
                { "EG", 0.46 },   // Mısır
                { "ZA", 0.94 },   // Güney Afrika

                // Güney Amerika
                { "BR", 0.09 },   // Brezilya
                { "AR", 0.33 },   // Arjantin
                { "CL", 0.27 },   // Şili
            };

        public CarbonData GetCarbonFactor(string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
            {
                return new CarbonData
                {
                    CO2PerKWh = GlobalDefault,
                    CountryCode = "DEFAULT"
                };
            }

            string normalizedCode = countryCode.Trim().ToUpperInvariant();

            if (EmissionFactors.TryGetValue(normalizedCode, out double factor))
            {
                return new CarbonData
                {
                    CO2PerKWh = factor,
                    CountryCode = normalizedCode
                };
            }

            return new CarbonData
            {
                CO2PerKWh = GlobalDefault,
                CountryCode = "DEFAULT"
            };
        }
    }
}
