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

        // Block deleting an AdventurePark if any Attraction references it
        modelBuilder.Entity<Attraction>()
            .HasOne(a => a.Park)
            .WithMany()
            .HasForeignKey(a => a.ParkID)
            .OnDelete(DeleteBehavior.Restrict);

        // Block deleting an Attraction if any Booking references it
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Attraction)
            .WithMany()
            .HasForeignKey(b => b.AttractionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Block deleting an AdventurePark if any Booking references park_id directly
        modelBuilder.Entity<Booking>()
            .HasOne<AdventurePark>()
            .WithMany()
            .HasForeignKey(b => b.ParkID)
            .OnDelete(DeleteBehavior.Restrict);

        // Optional: also prevent deleting a Customer who still has Bookings
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Customer)
            .WithMany()
            .HasForeignKey(b => b.CustomerID)
            .OnDelete(DeleteBehavior.Restrict);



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