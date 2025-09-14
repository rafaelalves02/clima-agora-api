namespace ClimaAgora.Api.Models
{
    public class CurrentWeatherRequest
    {
        public double Lat { get; set; }

        public double Lon { get; set; }

        public string Unit { get; set; } = "metric";
    }
}
