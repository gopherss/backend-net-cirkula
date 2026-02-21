using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cirkula.Api.Data;
using Cirkula.Api.Models;
using Cirkula.Api.DTOs;

namespace Cirkula.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StoresController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/stores?latitude=-12.0464&longitude=-77.0428
        [HttpGet]
        public async Task<ActionResult<StoresWrapperDto>> GetStores(
    [FromQuery] double latitude,
    [FromQuery] double longitude)
        {
            var now = DateTime.Now.TimeOfDay;

            var stores = await _context.Stores.ToListAsync();

            var result = stores.Select(store =>
            {
                var distance = CalculateDistance(
                    latitude,
                    longitude,
                    store.Latitude,
                    store.Longitude);

                var isOpen = now >= store.OpenTime && now <= store.CloseTime;

                return new StoreResponseDto
                {
                    Id = store.Id,
                    Name = store.Name,
                    BannerUrl = store.BannerUrl,
                    Latitude = store.Latitude,
                    Longitude = store.Longitude,
                    OpenTime = DateTime.Today.Add(store.OpenTime)
                                .ToString("hh:mm tt"),
                    CloseTime = DateTime.Today.Add(store.CloseTime)
                                .ToString("hh:mm tt"),
                    DistanceInKm = Math.Round(distance, 1),
                    IsOpen = isOpen
                };
            })
            .OrderBy(s => s.DistanceInKm)
            .ToList();

            var response = new StoresWrapperDto
            {
                Stores = result
            };

            return Ok(response);
        }
        // GET: api/stores/2?latitude=-12.0464&longitude=-77.0428
        [HttpGet("{id}")]
        public async Task<ActionResult<StoreResponseDto>> GetStore(
            int id,
            [FromQuery] double latitude,
            [FromQuery] double longitude)
        {
            var store = await _context.Stores.FindAsync(id);

            if (store == null)
                return NotFound();

            var now = DateTime.Now.TimeOfDay;

            var distance = CalculateDistance(
                latitude,
                longitude,
                store.Latitude,
                store.Longitude);

            var isOpen = now >= store.OpenTime && now <= store.CloseTime;

            var result = new StoreResponseDto
            {
                Id = store.Id,
                Name = store.Name,
                BannerUrl = store.BannerUrl,
                Latitude = store.Latitude,
                Longitude = store.Longitude,
                OpenTime = DateTime.Today.Add(store.OpenTime)
                            .ToString("hh:mm tt"),
                CloseTime = DateTime.Today.Add(store.CloseTime)
                            .ToString("hh:mm tt"),
                DistanceInKm = Math.Round(distance, 1),
                IsOpen = isOpen
            };

            return Ok(result);
        }

        // POST
        [HttpPost]
        public async Task<ActionResult<Store>> PostStore(Store store)
        {
            _context.Stores.Add(store);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStore), new { id = store.Id }, store);
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStore(int id, Store store)
        {
            if (id != store.Id)
                return BadRequest();

            _context.Entry(store).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStore(int id)
        {
            var store = await _context.Stores.FindAsync(id);

            if (store == null)
                return NotFound();

            _context.Stores.Remove(store);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371;
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private static double ToRadians(double angle)
        {
            return angle * Math.PI / 180;
        }
    }
}
