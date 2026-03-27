using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace IceCity
    {
        public class WeatherService
        {
            public async Task GetWeather()
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = "https://api.open-meteo.com/v1/forecast?latitude=31.2&longitude=29.9&daily=temperature_2m_max,temperature_2m_min,precipitation_sum&timezone=auto";

                    var response = await client.GetStringAsync(url);

                    using (JsonDocument doc = JsonDocument.Parse(response))
                    {
                        var daily = doc.RootElement.GetProperty("daily");

                        var dates = daily.GetProperty("time").EnumerateArray();
                        var maxTemps = daily.GetProperty("temperature_2m_max").EnumerateArray();
                        var minTemps = daily.GetProperty("temperature_2m_min").EnumerateArray();
                        var rain = daily.GetProperty("precipitation_sum").EnumerateArray();

                        Console.WriteLine("\n=== Weather Data ===");

                        while (dates.MoveNext() && maxTemps.MoveNext() && minTemps.MoveNext() && rain.MoveNext())
                        {
                            Console.WriteLine(
                                $"{dates.Current.GetString()} | " +
                                $"Max: {maxTemps.Current.GetDouble()}°C | " +
                                $"Min: {minTemps.Current.GetDouble()}°C | " +
                                $"Rain: {rain.Current.GetDouble()} mm"
                            );
                        }
                    }
                }
            }
        }
    
}

