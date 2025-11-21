using Microsoft.EntityFrameworkCore;
using Mvclab.Models.Entities;

namespace Mvclab.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}
