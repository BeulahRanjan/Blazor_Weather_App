namespace WeatherApp.Models
{
    public class WeatherResponse
    {
        public required Main Main { get; set; }
        public required List<Weather> Weather { get; set; }
        public required Wind Wind { get; set; }
        public required string Name { get; set; }
}


    public class Main
    {
        public double Temp { get; set; }
        public double Feels_like { get; set; }
        public double Temp_min { get; set; }
        public double Temp_max { get; set; }
        public int Humidity { get; set; }
    }

    public class Weather
    {
        public required string Description { get; set; }
        public required string Icon { get; set; }
    }

    public class Wind
    {
        public double Speed { get; set; }
    }
}
