using Cirkula.Api.Models;

namespace Cirkula.Api.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            if (context.Stores.Any())
                return;

            var stores = new List<Store>
            {
                new Store
                {
                    Name = "Tienda Manhattan Central",
                    BannerUrl = "https://example.com/banner-ny.jpg",
                    Latitude = 40.7580,
                    Longitude = -73.9855,
                    OpenTime = new TimeSpan(9,0,0),
                    CloseTime = new TimeSpan(21,0,0)
                },
                new Store
                {
                    Name = "Tienda LA Downtown",
                    BannerUrl = "https://example.com/banner-la.jpg",
                    Latitude = 34.0522,
                    Longitude = -118.2437,
                    OpenTime = new TimeSpan(10,0,0),
                    CloseTime = new TimeSpan(20,30,0)
                },
                new Store
                {
                    Name = "Tienda Miami Beach",
                    BannerUrl = "https://example.com/banner-miami.jpg",
                    Latitude = 25.7617,
                    Longitude = -80.1918,
                    OpenTime = new TimeSpan(8,30,0),
                    CloseTime = new TimeSpan(22,0,0)
                },
                new Store
                {
                    Name = "Tienda Night Market",
                    BannerUrl = "https://example.com/banner-night.jpg",
                    Latitude = 36.1699,
                    Longitude = -115.1398,
                    OpenTime = new TimeSpan(22,0,0),
                    CloseTime = new TimeSpan(2,0,0)
                },
                new Store
                {
                    Name = "Tienda Lima Centro",
                    BannerUrl = "https://example.com/banner-lima.jpg",
                    Latitude = -12.0464,
                    Longitude = -77.0428,
                    OpenTime = new TimeSpan(8,0,0),
                    CloseTime = new TimeSpan(22,0,0)
                }
            };

            context.Stores.AddRange(stores);
            context.SaveChanges();
        }
    }
}