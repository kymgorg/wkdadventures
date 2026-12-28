using Microsoft.EntityFrameworkCore;
using wkdaventures_mirror.Models;

namespace wkdaventures_mirror.Data;

public class WkdAdventuresContext(DbContextOptions<WkdAdventuresContext> options)
    : DbContext(options)
{
    public DbSet<Booking> Bookings { get; set; } = default!;
    public DbSet<Customer> Customers { get; set; } = default!;
    public DbSet<Attraction> Attractions { get; set; } = default!;

    public DbSet<AdventurePark> AdventureParks { get; set; } = default!;

    public DbSet<HealthAndSafety> HealthAndSafeties { get; set; } = default!;

    public DbSet<Administrator> Administrators { get; set; } = default!;

    // Read-only SQL views
    public DbSet<CustomerBookingSummary> CustomerBookingSummaries { get; set; } = default!;
    public DbSet<AttractionParkSummary> AttractionParkSummaries { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CustomerBookingSummary>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vw_CustomerBookings", "dbo");
            });

        modelBuilder.Entity<AttractionParkSummary>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("vw_AttractionParks", "dbo");
        });
    }


  
}