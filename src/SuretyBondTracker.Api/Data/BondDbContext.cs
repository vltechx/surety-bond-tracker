using Microsoft.EntityFrameworkCore;
using SuretyBondTracker.Api.Models;

namespace SuretyBondTracker.Api.Data;

public class BondDbContext(DbContextOptions<BondDbContext> options) : DbContext(options)
{
    public DbSet<Principal> Principals => Set<Principal>();

    public DbSet<Bond> Bonds => Set<Bond>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Principal>(principal =>
        {
            principal.Property(p => p.Name).HasMaxLength(200);
            principal.Property(p => p.State).HasMaxLength(2);
            principal.Property(p => p.ApprovedLimit).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Bond>(bond =>
        {
            bond.Property(b => b.BondNumber).HasMaxLength(30);
            bond.HasIndex(b => b.BondNumber).IsUnique();

            // Stored as text so rows are readable in SQL and reordering the enum can't change their meaning.
            bond.Property(b => b.Type).HasConversion<string>().HasMaxLength(20);
            bond.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);

            bond.Property(b => b.Obligee).HasMaxLength(200);
            bond.Property(b => b.BondAmount).HasPrecision(18, 2);
            bond.Property(b => b.Premium).HasPrecision(18, 2);

            // For the expiring-bonds report. Holds only the bonds the report can return, with every column it needs.
            // The filter must match the report's status condition, or SQL Server won't use this index.
            bond.HasIndex(b => b.ExpiryDate)
                .HasDatabaseName("IX_Bonds_ExpiryDate_Open")
                .HasFilter("[Status] IN (N'Active', N'Expiring')")
                .IncludeProperties(b => new
                {
                    b.BondNumber,
                    b.Type,
                    b.PrincipalId,
                    b.Obligee,
                    b.BondAmount,
                    b.Premium,
                    b.EffectiveDate,
                    b.Status
                });

            // A principal that still has bonds can't be deleted.
            bond.HasOne(b => b.Principal)
                .WithMany(p => p.Bonds)
                .HasForeignKey(b => b.PrincipalId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
