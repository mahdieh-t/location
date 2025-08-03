using LocationService.Entities;
using Microsoft.EntityFrameworkCore;

public class LocationDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ProvinceEntity> Provinces { get; set; }
    public DbSet<CityEntity> Cities { get; set; }
    public DbSet<AddressEntity> Addresses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
