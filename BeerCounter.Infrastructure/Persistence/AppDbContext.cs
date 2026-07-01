using BeerCounter.Application.Abstractions.Data;
using BeerCounter.Domain.BeerEntries;
using BeerCounter.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace BeerCounter.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext, IUnitOfWork
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<BeerEntry> BeerEntries => Set<BeerEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
