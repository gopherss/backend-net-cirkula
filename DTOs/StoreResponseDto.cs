namespace Cirkula.Api.DTOs
{
    public class StoreResponseDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string BannerUrl { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public required string OpenTime { get; set; }
        public required string CloseTime { get; set; }
        public double DistanceInKm  { get; set; }
        public bool IsOpen { get; set; }
    }

}