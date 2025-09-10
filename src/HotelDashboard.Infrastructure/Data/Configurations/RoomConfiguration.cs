using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Infrastructure.Data.Configurations
{
    public class RoomConfiguration : BaseEntityConfiguration<Room>
    {
        public override void Configure(EntityTypeBuilder<Room> builder)
        {
            base.Configure(builder);

            builder.ToTable("Rooms");

            // Properties
            builder.Property(r => r.HotelId)
                .IsRequired();

            builder.Property(r => r.RoomTypeId)
                .IsRequired();

            builder.Property(r => r.RoomNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(r => r.Floor)
                .IsRequired();

            builder.Property(r => r.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(r => r.Notes)
                .HasMaxLength(1000);

            builder.Property(r => r.LastCleanedAt)
                .IsRequired(false);

            builder.Property(r => r.LastMaintenanceAt)
                .IsRequired(false);

            // Relationships
            builder.HasOne(r => r.Hotel)
                .WithMany(h => h.Rooms)
                .HasForeignKey(r => r.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(r => r.RoomBookings)
                .WithOne(rb => rb.Room)
                .HasForeignKey(rb => rb.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            // Constraints
            builder.HasIndex(r => new { r.HotelId, r.RoomNumber })
                .IsUnique()
                .HasDatabaseName("IX_Rooms_HotelId_RoomNumber");

            // Green Computing: Performance indexes
            builder.HasIndex(r => new { r.HotelId, r.Status })
                .HasDatabaseName("IX_Rooms_HotelId_Status");

            builder.HasIndex(r => r.RoomTypeId)
                .HasDatabaseName("IX_Rooms_RoomTypeId");
        }
    }
}