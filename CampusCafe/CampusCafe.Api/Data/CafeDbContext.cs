using CampusCafe.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusCafe.Api.Data
{
    public class CafeDbContext : DbContext
    {
        public CafeDbContext(DbContextOptions<CafeDbContext> options) : base(options)
        {
        }
        public DbSet<CafeOrder> CafeOrder { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<Student> Student { get; set; }
    }
}
