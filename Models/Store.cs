namespace Cirkula.Api.Models
{
    public class Store
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string BannerUrl { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public TimeSpan OpenTime { get; set; }
        public TimeSpan CloseTime { get; set; }
    }
}