using BeerCounter.Domain.Rooms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeerCounter.Infrastructure.Configurations;

public sealed class RoomMemberConfiguration : IEntityTypeConfiguration<RoomMember>
{
    public void Configure(EntityTypeBuilder<RoomMember> entity)
    {
        entity.ToTable("room_members");

        entity.HasKey(member => new { member.Username, member.RoomId });

        entity.Property(member => member.Username)
            .HasColumnName("username")
            .HasMaxLength(10)
            .IsRequired();

        entity.Property(member => member.RoomId)
            .HasColumnName("room_id");

        entity.Property(member => member.JoinedAt)
            .HasColumnName("joined_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()");

        entity.HasOne(member => member.User)
            .WithMany()
            .HasForeignKey(member => member.Username)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(member => member.Room)
            .WithMany(room => room.Members)
            .HasForeignKey(member => member.RoomId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
