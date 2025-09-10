using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Infrastructure.Data.Configurations
{
    public class ServiceConfiguration : BaseEntityConfiguration<Service>
    {
        public override void Configure(EntityTypeBuilder<Service> builder)
        {
            base.Configure(builder);

            builder.ToTable("Services");

            // Properties
            builder.Property(s => s.HotelId)
                .IsRequired();

            builder.Property(s => s.ServiceName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(s => s.Category)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(s => s.IsPerPerson)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(s => s.IsPerNight)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(s => s.ImageUrl)
                .HasMaxLength(500);

            builder.Property(s => s.SortOrder)
                .IsRequired()
                .HasDefaultValue(0);

            // Value object: Price (Money)
            builder.OwnsOne(s => s.Price, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(10,2)")
                    .HasColumnName("Price");

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("PriceCurrency")
                    .HasDefaultValue("USD");
            });

            // Relationships
            builder.HasOne(s => s.Hotel)
                .WithMany(h => h.Services)
                .HasForeignKey(s => s.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            // Green Computing: Indexes
            builder.HasIndex(s => new { s.HotelId, s.Category, s.SortOrder })
                .HasDatabaseName("IX_Services_HotelId_Category_SortOrder");
        }
    }
}
