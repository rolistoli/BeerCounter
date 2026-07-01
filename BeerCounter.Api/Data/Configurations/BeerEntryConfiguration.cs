using BeerCounter.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeerCounter.Api.Data.Configurations;

public class BeerEntryConfiguration : IEntityTypeConfiguration<BeerEntry>
{
    public void Configure(EntityTypeBuilder<BeerEntry> entity)
    {
        entity.ToTable("beer_entries");

        entity.HasKey(x => x.Id);

        entity.Property(x => x.Id)
            .HasColumnName("id");

        entity.Property(x => x.Username)
            .HasColumnName("username")
            .HasMaxLength(10)
            .IsRequired();

        entity.Property(x => x.Quantity)
            .HasColumnName("quantity")
            .HasDefaultValue(1)
            .IsRequired();

        entity.ToTable(t =>
            t.HasCheckConstraint(
                "ck_beer_entries_quantity_positive",
                "quantity > 0"
            ));

        entity.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()");

        entity.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.Username)
            .OnDelete(DeleteBehavior.Cascade);
    }
}