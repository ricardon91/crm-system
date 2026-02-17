using CRM.Domain.Entities;
using CRM.Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Data.Context;

public class CRMDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public CRMDbContext(DbContextOptions<CRMDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<Opportunity> Opportunities => Set<Opportunity>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Activity> Activities => Set<Activity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customer Configuration
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CompanyName).HasMaxLength(200);
            entity.OwnsOne(e => e.Email, email =>
            {
                email.Property(e => e.Value).IsRequired().HasMaxLength(255).HasColumnName("Email");
            });
            entity.OwnsOne(e => e.Phone, phone =>
            {
                phone.Property(p => p.Value).HasMaxLength(20).HasColumnName("Phone");
            });
            entity.OwnsOne(e => e.Address, address =>
            {
                address.Property(a => a.Street).HasMaxLength(200).HasColumnName("AddressStreet");
                address.Property(a => a.City).HasMaxLength(100).HasColumnName("AddressCity");
                address.Property(a => a.State).HasMaxLength(100).HasColumnName("AddressState");
                address.Property(a => a.PostalCode).HasMaxLength(20).HasColumnName("AddressPostalCode");
                address.Property(a => a.Country).HasMaxLength(100).HasColumnName("AddressCountry");
            });
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Lead Configuration
        modelBuilder.Entity<Lead>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.OwnsOne(e => e.Email, email =>
            {
                email.Property(e => e.Value).IsRequired().HasMaxLength(255).HasColumnName("Email");
            });
            entity.OwnsOne(e => e.Phone, phone =>
            {
                phone.Property(p => p.Value).HasMaxLength(20).HasColumnName("Phone");
            });
            entity.HasOne(e => e.AssignedToUser)
                  .WithMany(u => u.AssignedLeads)
                  .HasForeignKey(e => e.AssignedToUserId)
                  .OnDelete(DeleteBehavior.SetNull);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Opportunity Configuration
        modelBuilder.Entity<Opportunity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.HasOne(e => e.Customer)
                  .WithMany(c => c.Opportunities)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.AssignedToUser)
                  .WithMany(u => u.AssignedOpportunities)
                  .HasForeignKey(e => e.AssignedToUserId)
                  .OnDelete(DeleteBehavior.SetNull);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Contact Configuration
        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.OwnsOne(e => e.Email, email =>
            {
                email.Property(e => e.Value).IsRequired().HasMaxLength(255).HasColumnName("Email");
            });
            entity.OwnsOne(e => e.Phone, phone =>
            {
                phone.Property(p => p.Value).HasMaxLength(20).HasColumnName("Phone");
            });
            entity.OwnsOne(e => e.MobilePhone, phone =>
            {
                phone.Property(p => p.Value).HasMaxLength(20).HasColumnName("MobilePhone");
            });
            entity.HasOne(e => e.Customer)
                  .WithMany(c => c.Contacts)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Activity Configuration
        modelBuilder.Entity<Activity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Subject).IsRequired().HasMaxLength(200);
            entity.HasOne(e => e.AssignedToUser)
                  .WithMany(u => u.AssignedActivities)
                  .HasForeignKey(e => e.AssignedToUserId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Lead)
                  .WithMany(l => l.Activities)
                  .HasForeignKey(e => e.LeadId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Customer)
                  .WithMany(c => c.Activities)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Opportunity)
                  .WithMany(o => o.Activities)
                  .HasForeignKey(e => e.OpportunityId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Contact)
                  .WithMany(c => c.Activities)
                  .HasForeignKey(e => e.ContactId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // User Configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.Id = Guid.NewGuid();
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
