namespace ClimaAgora.Api.Models
{
    public class CurrentWeatherResult
    {
        public List<WeatherInfo>? Weather { get; set; }
        public MainWeatherInfo? Main { get; set; }
    }

    public class WeatherInfo
    {
        public required string Main { get; set; }       
        public required string Description { get; set; } 
        public required string Icon { get; set; }        
    }

    public class MainWeatherInfo
    {
        public double Temp { get; set; }
        public double Feels_like { get; set; }
        public int Humidity { get; set; }
    }
}
