using System.Globalization;
using System.Text.Json.Serialization;

namespace RhymeContest.Services
{
    public class WeatherForecastService
    {
        private readonly HttpClient _http;
        public WeatherLocation? Location
        {
            get;
            private set;
        }

        public WeatherForecastService(HttpClient http)
        {
            _http = http;
        }
        public async Task<WeatherForecast[]> GetForecastAsync(DateOnly startDate)
        {
            try
            {
                Location = await GetLocationByIpAsync();

                if (Location is null)
                    return Array.Empty<WeatherForecast>();

                var url = "https://api.open-meteo.com/v1/forecast" +
                    $"?latitude={Location.Latitude.ToString(CultureInfo.InvariantCulture)}" +
                    $"&longitude={Location.Longitude.ToString(CultureInfo.InvariantCulture)}" +
                    "&daily=temperature_2m_max,temperature_2m_min,weather_code" +
                    "&timezone=auto" +
                    "&forecast_days=16";

                using var response = await _http.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return Array.Empty<WeatherForecast>();

                var weather = await response.Content.ReadFromJsonAsync<OpenMeteoResponse>();

                if (weather?.Daily is null)
                    return Array.Empty<WeatherForecast>();

                var count = new[]
                {
                    weather.Daily.Time.Length,
                    weather.Daily.TemperatureMax.Length,
                    weather.Daily.WeatherCode.Length
                }.Min();

                return weather.Daily.Time
                    .Take(count)
                    .Select((date, i) => new WeatherForecast
                    {
                        Date = DateOnly.Parse(date, CultureInfo.InvariantCulture),
                        TemperatureC = (int)Math.Round(weather.Daily.TemperatureMax[i]),
                        Summary = GetSummary(weather.Daily.WeatherCode[i])
                    })
                    .ToArray();
            }
            catch
            {
                return Array.Empty<WeatherForecast>();
            }
        }
        private async Task<WeatherLocation?> GetLocationByIpAsync()
        {
            try
            {
                var url = "http://ip-api.com/json/?fields=status,message,country,city,lat,lon,query";
                var result = await _http.GetFromJsonAsync<IpApiResponse>(url);

                if (result?.Status != "success")
                    return null;

                return new WeatherLocation
                {
                    City = result.City,
                    Country = result.Country,
                    Latitude = result.Lat,
                    Longitude = result.Lon,
                    Ip = result.Query
                };
            }
            catch
            {
                return null;
            }
        }
        private static string GetSummary(int code) => code switch
        {
            0 => "Ясно",
            1 => "Преимущественно ясно",
            2 => "Переменная облачность",
            3 => "Пасмурно",
            45 or 48 => "Туман",
            51 => "Слабая морось",
            53 => "Морось",
            55 => "Сильная морось",
            56 or 57 => "Ледяная морось",
            61 => "Небольшой дождь",
            63 => "Дождь",
            65 => "Сильный дождь",
            66 or 67 => "Ледяной дождь",
            71 => "Небольшой снег",
            73 => "Снег",
            75 => "Сильный снег",
            77 => "Снежные зёрна",
            80 => "Кратковременный дождь",
            81 => "Ливень",
            82 => "Сильный ливень",
            85 => "Снежный заряд",
            86 => "Сильный снегопад",
            95 => "Гроза",
            96 => "Гроза с градом",
            99 => "Сильная гроза с градом",
            _ => "Переменная погода"
        };
    }

    public class WeatherLocation
    {
        public string? City { get; set; }

        public string? Country { get; set; }

        public string? Ip { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string DisplayName => string.Join(", ", new[] { City, Country }.Where(x => !string.IsNullOrWhiteSpace(x)));
    }

    public class IpApiResponse
    {
        [JsonPropertyName("status")] public string? Status { get; set; }
        [JsonPropertyName("message")] public string? Message { get; set; }
        [JsonPropertyName("country")] public string? Country { get; set; }
        [JsonPropertyName("city")] public string? City { get; set; }
        [JsonPropertyName("lat")] public double Lat { get; set; }
        [JsonPropertyName("lon")] public double Lon { get; set; }
        [JsonPropertyName("query")] public string? Query { get; set; }
    }

    public class OpenMeteoResponse
    {
        [JsonPropertyName("daily")] public OpenMeteoDaily? Daily { get; set; }
    }

    public class OpenMeteoDaily
    {
        [JsonPropertyName("time")] public string[] Time { get; set; } = [];
        [JsonPropertyName("temperature_2m_max")] public double[] TemperatureMax { get; set; } = [];
        [JsonPropertyName("temperature_2m_min")] public double[] TemperatureMin { get; set; } = [];
        [JsonPropertyName("weather_code")] public int[] WeatherCode { get; set; } = [];
    }
}
