using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Infrastructure.Data.Configurations
{
    public class BookingConfiguration : BaseEntityConfiguration<Booking>
    {
        public override void Configure(EntityTypeBuilder<Booking> builder)
        {
            base.Configure(builder);

            builder.ToTable("Bookings");

            // Properties
            builder.Property(b => b.BookingReference)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(b => b.HotelId)
                .IsRequired();

            builder.Property(b => b.GuestId)
                .IsRequired();

            builder.Property(b => b.CheckInDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(b => b.CheckOutDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(b => b.Adults)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(b => b.Children)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(b => b.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(b => b.PaymentStatus)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(b => b.Source)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(b => b.SpecialRequests)
                .HasMaxLength(1000);

            builder.Property(b => b.CheckInTime)
                .HasColumnType("datetime2");

            builder.Property(b => b.CheckOutTime)
                .HasColumnType("datetime2");

            builder.Property(b => b.Notes)
                .HasMaxLength(2000);

            builder.Property(b => b.DiscountPercentage)
                .HasColumnType("decimal(5,2)");

            // Value objects: Money
            builder.OwnsOne(b => b.TotalAmount, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(12,2)")
                    .HasColumnName("TotalAmount");

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("TotalAmountCurrency")
                    .HasDefaultValue("USD");
            });

            builder.OwnsOne(b => b.PaidAmount, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(12,2)")
                    .HasColumnName("PaidAmount")
                    .HasDefaultValue(0);

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("PaidAmountCurrency")
                    .HasDefaultValue("USD");
            });

            builder.OwnsOne(b => b.DiscountAmount, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnType("decimal(12,2)")
                    .HasColumnName("DiscountAmount")
                    .HasDefaultValue(0);

                money.Property(m => m.Currency)
                    .HasMaxLength(3)
                    .HasColumnName("DiscountAmountCurrency")
                    .HasDefaultValue("USD");
            });

            // Relationships
            builder.HasOne(b => b.Hotel)
                .WithMany(h => h.Bookings)
                .HasForeignKey(b => b.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Guest)
                .WithMany(g => g.Bookings)
                .HasForeignKey(b => b.GuestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(b => b.RoomBookings)
                .WithOne(rb => rb.Booking)
                .HasForeignKey(rb => rb.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(b => b.GuestServices)
                .WithOne(gs => gs.Booking)
                .HasForeignKey(gs => gs.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // Constraints
            builder.HasIndex(b => b.BookingReference)
                .IsUnique()
                .HasDatabaseName("IX_Bookings_BookingReference");

            // Green Computing: Performance indexes for dashboard queries
            builder.HasIndex(b => new { b.HotelId, b.CheckInDate })
                .HasDatabaseName("IX_Bookings_HotelId_CheckInDate");

            builder.HasIndex(b => new { b.HotelId, b.Status })
                .HasDatabaseName("IX_Bookings_HotelId_Status");

            builder.HasIndex(b => new { b.GuestId, b.CheckInDate })
                .HasDatabaseName("IX_Bookings_GuestId_CheckInDate");

            builder.HasIndex(b => b.CreatedAt)
                .HasDatabaseName("IX_Bookings_CreatedAt");

            // Check constraint for dates
            builder.HasCheckConstraint("CHK_Booking_Dates", "[CheckOutDate] > [CheckInDate]");
        }
    }
}
