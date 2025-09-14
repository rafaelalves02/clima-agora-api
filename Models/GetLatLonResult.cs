namespace ClimaAgora.Api.Models
{
    public class GetLatLonResult
    {
        public IList<CityFound>? Cities { get; set; }
    }

    public class CityFound
    {
        public required string Name { get; set; }

        public required string State { get; set; }

        public double Lat { get; set; }

        public double Lon { get; set; }

    }
}
