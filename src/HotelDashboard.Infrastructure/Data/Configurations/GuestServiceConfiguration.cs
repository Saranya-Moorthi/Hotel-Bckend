using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Infrastructure.Data.Configurations
{
    public class GuestServiceConfiguration : BaseEntityConfiguration<GuestService>
    {
        public override void Configure(EntityTypeBuilder<GuestService> builder)
        {
            base.Configure(builder);

            builder.ToTable("GuestServices");

            // Properties
            builder.Property(gs => gs.BookingId)
                .IsRequired();

            builder.Property(gs => gs.ServiceId)
                .IsRequired();

            builder.Property(gs => gs.Quantity)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(gs => gs.ServiceDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(gs => gs.Notes)
                .HasMaxLength(500);

            // Value objects: Money
            builder.OwnsOne(gs => gs.UnitPrice, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(10,2)")
                    .HasColumnName("UnitPrice");

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("UnitPriceCurrency")
                    .HasDefaultValue("USD");
            });

            builder.OwnsOne(gs => gs.TotalAmount, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(10,2)")
                    .HasColumnName("TotalAmount");

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("TotalAmountCurrency")
                    .HasDefaultValue("USD");
            });

            // Relationships
            builder.HasOne(gs => gs.Booking)
                .WithMany(b => b.GuestServices)
                .HasForeignKey(gs => gs.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(gs => gs.Service)
                .WithMany()
                .HasForeignKey(gs => gs.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            // Green Computing: Indexes for revenue analysis
            builder.HasIndex(gs => new { gs.ServiceDate, gs.ServiceId })
                .HasDatabaseName("IX_GuestServices_ServiceDate_ServiceId");

            builder.HasIndex(gs => gs.BookingId)
                .HasDatabaseName("IX_GuestServices_BookingId");
        }
    }
}