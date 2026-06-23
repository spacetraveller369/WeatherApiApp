using System;
using System.Text.Json;
using System.Threading.Tasks;
using RestSharp;

namespace WeatherApiApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введите название города на английском (например, Odesa, Kyiv, London): ");
            string city = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(city))
            {
                Console.WriteLine("Название города не может быть пустым.");
                return;
            }

            
            var options = new RestClientOptions($"https://wttr.in/{city}?format=j1");
            var client = new RestClient(options);
            var request = new RestRequest();

            
            request.AddHeader("User-Agent", "Weather-Console-App");

            try
            {
                Console.WriteLine("\nЗапрос прогноза погоды...");
                var response = await client.ExecuteAsync(request);

                if (response.IsSuccessful && response.Content != null)
                {
                    using JsonDocument doc = JsonDocument.Parse(response.Content);
                    JsonElement root = doc.RootElement;

                    
                    var currentCondition = root.GetProperty("current_condition")[0];
                    string tempC = currentCondition.GetProperty("temp_C").GetString();
                    string humidity = currentCondition.GetProperty("humidity").GetString();
                    
                    string weatherDesc = currentCondition.GetProperty("weatherDesc")[0].GetProperty("value").GetString();

                    Console.WriteLine($"\n======= ПОГОДА В ГОРОДЕ {city.ToUpper()} НА СЕГОДНЯ =======");
                    Console.WriteLine($"Текущая температура: {tempC}°C");
                    Console.WriteLine($"Описание: {weatherDesc}");
                    Console.WriteLine($"Влажность воздуха: {humidity}%");

                    
                    var tomorrow = root.GetProperty("weather")[1];
                    string dateTomorrow = tomorrow.GetProperty("date").GetString();
                    string maxTemp = tomorrow.GetProperty("maxtempC").GetString();
                    string minTemp = tomorrow.GetProperty("mintempC").GetString();

                    
                    var tomorrowHourly = tomorrow.GetProperty("hourly")[4];
                    string windSpeed = tomorrowHourly.GetProperty("windspeedKmph").GetString();
                    string tomorrowDesc = tomorrowHourly.GetProperty("weatherDesc")[0].GetProperty("value").GetString();
                    string tomorrowHumidity = tomorrowHourly.GetProperty("humidity").GetString();

                    Console.WriteLine($"\n======= ПРОГНОЗ НА ЗАВТРА ({dateTomorrow}) =======");
                    Console.WriteLine($"Температура: от {minTemp}°C до {maxTemp}°C");
                    Console.WriteLine($"Погодные условия: {tomorrowDesc}");
                    Console.WriteLine($"Скорость ветра: {windSpeed} км/ч");
                    Console.WriteLine($"Влажность воздуха: {tomorrowHumidity}%");
                }
                else
                {
                    Console.WriteLine($"\nНе удалось получить погоду. Проверьте название города. Код: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка при отправке запроса: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для завершения...");
            Console.ReadKey();
        }
    }
}
