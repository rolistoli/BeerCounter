using BeerCounter.Domain.BeerEntries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeerCounter.Infrastructure.Configurations;

public sealed class BeerEntryConfiguration : IEntityTypeConfiguration<BeerEntry>
{
    public void Configure(EntityTypeBuilder<BeerEntry> entity)
    {
        entity.ToTable("beer_entries");

        entity.HasKey(beerEntry => beerEntry.Id);

        entity.Property(beerEntry => beerEntry.Id)
            .HasColumnName("id");

        entity.Property(beerEntry => beerEntry.Username)
            .HasColumnName("username")
            .HasMaxLength(10)
            .IsRequired();

        entity.Property(beerEntry => beerEntry.RoomId)
            .HasColumnName("room_id");

        entity.HasIndex(beerEntry => beerEntry.RoomId);

        entity.Property(beerEntry => beerEntry.Quantity)
            .HasColumnName("quantity")
            .HasDefaultValue(1)
            .IsRequired();

        entity.ToTable(table =>
            table.HasCheckConstraint(
                "ck_beer_entries_quantity_positive",
                "quantity > 0"));

        entity.Property(beerEntry => beerEntry.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()");

        entity.HasOne(beerEntry => beerEntry.User)
            .WithMany()
            .HasForeignKey(beerEntry => beerEntry.Username)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(beerEntry => beerEntry.Room)
            .WithMany()
            .HasForeignKey(beerEntry => beerEntry.RoomId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
