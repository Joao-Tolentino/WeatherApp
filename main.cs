// Imports
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

// Class to make the Api Request
class ApiRequest
{
    private static readonly HttpClient client = new HttpClient();

    // Get the data using the external API by request.
    public static async Task<string?> GetDataAsync(string url)
    {
        try
        {
            // Use the already formated url.
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine("\nException Caught!");
            Console.WriteLine("Message :{0} ", e.Message);
            return null;
        }
    }
}

// Class to get the current location by IP adress
class LocationService
{
    // IP-based geolocation - works everywhere, no permissions needed.
    public static async Task<(double lat, double lon)> GetLocationByIPAsync()
    {
        try
        {
            using HttpClient client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(10);
            
            // Formats the url to get the lat/lon from the api service.
            string response = await client.GetStringAsync("http://ip-api.com/json/?fields=lat,lon");
            
            using JsonDocument doc = JsonDocument.Parse(response);
            JsonElement root = doc.RootElement;
            
            double latitude = root.GetProperty("lat").GetDouble();
            double longitude = root.GetProperty("lon").GetDouble();
            
            return (latitude, longitude);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Failed to get location: {e.Message}");
            // Default to London coordinates as fallback
            Console.WriteLine("Using default location (London)");
            return (51.5074, -0.1278);
        }
    }
}

class App
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("--------------------------WEATHER-APP--------------------------");
        
        // Get the Api key from the environment variables, check in case is not defined.
        string? apiKey = Environment.GetEnvironmentVariable("WEATHER_API_KEY");
        
        if (string.IsNullOrEmpty(apiKey))
        {
            Console.WriteLine("Error: WEATHER_API_KEY environment variable not set");
            Console.WriteLine("Please set it using:");
            Console.WriteLine("  Windows: set WEATHER_API_KEY=your_key_here");
            Console.WriteLine("  Linux/Mac: export WEATHER_API_KEY=your_key_here");
            return;
        }

        // Get location using IP address - works on all platforms
        (double latitude, double longitude) = await LocationService.GetLocationByIPAsync();

        // Get CURRENT weather data
        string url = $"https://api.weatherapi.com/v1/current.json?key={apiKey}&q={latitude},{longitude}&aqi=no";
        string? response = await ApiRequest.GetDataAsync(url);

        if (response == null)
        {
            Console.WriteLine("Failed to get weather data");
            return;
        }

        // Deserialize the response using System.Text.Json
        using JsonDocument currentDoc = JsonDocument.Parse(response);
        JsonElement currentRoot = currentDoc.RootElement;
        
        // Get current weather data
        double temp = currentRoot.GetProperty("current").GetProperty("temp_c").GetDouble();
        string? condition = currentRoot.GetProperty("current").GetProperty("condition").GetProperty("text").GetString();
        double humidity = currentRoot.GetProperty("current").GetProperty("humidity").GetDouble();
        double feelsLike = currentRoot.GetProperty("current").GetProperty("feelslike_c").GetDouble();

        // Get current time for better interpretation
        DateTime timeNow = DateTime.Now;

        // Print current weather data
        Console.WriteLine("=======================CURRENT WEATHER========================");
        Console.WriteLine($"Data Collected at: {timeNow:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"Temperature: {temp}°C (Feels like: {feelsLike}°C)");
        Console.WriteLine($"Condition: {condition}");
        Console.WriteLine($"Humidity: {humidity}%");

        // Get FORECAST weather data for next 3 days
        int days = 3;
        string forecastUrl = $"https://api.weatherapi.com/v1/forecast.json?key={apiKey}&q={latitude},{longitude}&days={days}&aqi=no&alerts=no";
        string? forecastResponse = await ApiRequest.GetDataAsync(forecastUrl);

        if (forecastResponse != null)
        {
            using JsonDocument forecastDoc = JsonDocument.Parse(forecastResponse);
            JsonElement forecastRoot = forecastDoc.RootElement;
            
            Console.WriteLine("===========================FORECAST===========================");
            
            // Get forecast days
            JsonElement forecastDays = forecastRoot.GetProperty("forecast").GetProperty("forecastday");
            
            for (int i = 0; i < forecastDays.GetArrayLength(); i++)
            {
                var day = forecastDays[i];
                // Date string with null check
                string date = day.GetProperty("date").GetString() ?? DateTime.Now.ToString("yyyy-MM-dd");
                var dayData = day.GetProperty("day");
                
                double maxTemp = dayData.GetProperty("maxtemp_c").GetDouble();
                double minTemp = dayData.GetProperty("mintemp_c").GetDouble();
                double avgTemp = dayData.GetProperty("avgtemp_c").GetDouble();
                string forecastCondition = dayData.GetProperty("condition")
                .GetProperty("text")
                .GetString() ?? "Unknown";
                double forecastHumidity = dayData.GetProperty("avghumidity").GetDouble();
                double chanceOfRain = dayData.GetProperty("daily_chance_of_rain").GetDouble();
                
                // Parse and format the date
                DateTime forecastDate = DateTime.Parse(date);
                
                Console.WriteLine($"Date: {forecastDate:dddd, MMMM d, yyyy}");
                Console.WriteLine($"Temperature: {avgTemp}°C (Min: {minTemp}°C, Max: {maxTemp}°C)");
                Console.WriteLine($"Condition: {forecastCondition}");
                Console.WriteLine($"Humidity: {forecastHumidity}%");
                Console.WriteLine($"Chance of Rain: {chanceOfRain}%");
                Console.WriteLine("---------------------------");
            }
            Console.WriteLine("==============================================================");
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}