using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Infrastructure.Data.Configurations
{
    public class RevenueRecordConfiguration : BaseEntityConfiguration<RevenueRecord>
    {
        public override void Configure(EntityTypeBuilder<RevenueRecord> builder)
        {
            base.Configure(builder);

            builder.ToTable("RevenueRecords");

            // Properties
            builder.Property(rr => rr.HotelId)
                .IsRequired();

            builder.Property(rr => rr.BookingId)
                .IsRequired(false);

            builder.Property(rr => rr.RevenueDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(rr => rr.RevenueType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(rr => rr.Description)
                .HasMaxLength(500);

            // Value objects: Money fields
            builder.OwnsOne(rr => rr.RoomRevenue, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(12,2)")
                    .HasColumnName("RoomRevenue")
                    .HasDefaultValue(0);

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("RoomRevenueCurrency")
                    .HasDefaultValue("USD");
            });

            builder.OwnsOne(rr => rr.ServiceRevenue, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(12,2)")
                    .HasColumnName("ServiceRevenue")
                    .HasDefaultValue(0);

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("ServiceRevenueCurrency")
                    .HasDefaultValue("USD");
            });

            builder.OwnsOne(rr => rr.TaxAmount, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(12,2)")
                    .HasColumnName("TaxAmount")
                    .HasDefaultValue(0);

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("TaxAmountCurrency")
                    .HasDefaultValue("USD");
            });

            builder.OwnsOne(rr => rr.DiscountAmount, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(12,2)")
                    .HasColumnName("DiscountAmount")
                    .HasDefaultValue(0);

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("DiscountAmountCurrency")
                    .HasDefaultValue("USD");
            });

            builder.OwnsOne(rr => rr.NetRevenue, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(12,2)")
                    .HasColumnName("NetRevenue")
                    .HasDefaultValue(0);

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("NetRevenueCurrency")
                    .HasDefaultValue("USD");
            });

            // Relationships
            builder.HasOne(rr => rr.Hotel)
                .WithMany()
                .HasForeignKey(rr => rr.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(rr => rr.Booking)
                .WithMany()
                .HasForeignKey(rr => rr.BookingId)
                .OnDelete(DeleteBehavior.SetNull);

            // Green Computing: Critical indexes for analytics
            builder.HasIndex(rr => new { rr.HotelId, rr.RevenueDate })
                .HasDatabaseName("IX_RevenueRecords_HotelId_RevenueDate");

            builder.HasIndex(rr => new { rr.RevenueDate, rr.RevenueType })
                .HasDatabaseName("IX_RevenueRecords_RevenueDate_RevenueType");

            // Unique constraint to prevent duplicate records
            builder.HasIndex(rr => new { rr.HotelId, rr.RevenueDate, rr.BookingId })
                .IsUnique()
                .HasDatabaseName("IX_RevenueRecords_HotelId_RevenueDate_BookingId");
        }
    }
}