using LaboratorySampleTracking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LaboratorySampleTracking.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users { get; set; }
    public DbSet<AnalysisRequest> AnalysisRequests { get; set; }
    public DbSet<AnalysisUpdate> AnalysisUpdates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasMany(user => user.AnalysisRequests)
            .WithOne(request => request.User)
            .HasForeignKey(request => request.UserId);

        modelBuilder.Entity<AnalysisRequest>()
            .HasMany(request => request.Updates)
            .WithOne(update => update.AnalysisRequest)
            .HasForeignKey(update => update.AnalysisRequestId);
    }
}