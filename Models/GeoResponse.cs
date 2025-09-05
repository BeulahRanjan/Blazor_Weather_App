namespace WeatherApp.Models
{
    public class GeoResponse
    {
        public required string Name { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
        public required string Country { get; set; }
        public required string State { get; set; }
    }
}
