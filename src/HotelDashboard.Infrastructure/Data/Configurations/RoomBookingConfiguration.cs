using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Infrastructure.Data.Configurations
{
    public class RoomBookingConfiguration : BaseEntityConfiguration<RoomBooking>
    {
        public override void Configure(EntityTypeBuilder<RoomBooking> builder)
        {
            base.Configure(builder);

            builder.ToTable("RoomBookings");

            // Properties
            builder.Property(rb => rb.BookingId)
                .IsRequired();

            builder.Property(rb => rb.RoomId)
                .IsRequired();

            builder.Property(rb => rb.CheckInDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(rb => rb.CheckOutDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(rb => rb.Notes)
                .HasMaxLength(1000);

            // Value object: RateAmount (Money)
            builder.OwnsOne(rb => rb.RateAmount, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(10,2)")
                    .HasColumnName("RateAmount");

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("RateCurrency")
                    .HasDefaultValue("USD");
            });

            // Relationships
            builder.HasOne(rb => rb.Booking)
                .WithMany(b => b.RoomBookings)
                .HasForeignKey(rb => rb.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(rb => rb.Room)
                .WithMany(r => r.RoomBookings)
                .HasForeignKey(rb => rb.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Green Computing: Indexes for availability queries
            builder.HasIndex(rb => new { rb.RoomId, rb.CheckInDate, rb.CheckOutDate })
                .HasDatabaseName("IX_RoomBookings_RoomId_Dates");

            builder.HasIndex(rb => rb.BookingId)
                .HasDatabaseName("IX_RoomBookings_BookingId");

            // Check constraint for dates
            builder.HasCheckConstraint("CHK_RoomBooking_Dates", "[CheckOutDate] > [CheckInDate]");
        }
    }
}
