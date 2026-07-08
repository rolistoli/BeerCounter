using BeerCounter.Domain.Rooms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeerCounter.Infrastructure.Configurations;

public sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> entity)
    {
        entity.ToTable("rooms");

        entity.HasKey(room => room.Id);

        entity.Property(room => room.Id)
            .HasColumnName("id");

        entity.Property(room => room.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(room => room.Code)
            .HasColumnName("code")
            .HasMaxLength(6)
            .IsRequired();

        entity.HasIndex(room => room.Code)
            .IsUnique();

        entity.Property(room => room.CreatedByUsername)
            .HasColumnName("created_by_username")
            .HasMaxLength(10);

        entity.Property(room => room.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()");

        entity.HasOne(room => room.CreatedBy)
            .WithMany()
            .HasForeignKey(room => room.CreatedByUsername)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
