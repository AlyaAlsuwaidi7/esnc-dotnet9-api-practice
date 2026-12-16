using Microsoft.EntityFrameworkCore;
using FalconCourier.Api.Models;
namespace FalconCourier.Api.Data
{
    public class FalconDbContext : DbContext
    {
        public FalconDbContext(DbContextOptions<FalconDbContext> options) : base(options)
        {
        }
        public DbSet<Customer>Customer { get; set; }
        public DbSet<Delivery>Delivery { get; set; }
        public DbSet<Parcel>Parcel { get; set; }
        public DbSet<Zone>Zone { get; set; }
    }
}
