using Microsoft.EntityFrameworkCore;
using TripPulse.Domain;

namespace TripPulse.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Trip> Trips => Set<Trip>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.HasPostgresExtension("postgis");
}