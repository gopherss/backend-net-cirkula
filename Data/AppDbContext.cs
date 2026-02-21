using Microsoft.EntityFrameworkCore;
using Cirkula.Api.Models;

namespace Cirkula.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options) { }

        public DbSet<Store> Stores { get; set; }
    }
}