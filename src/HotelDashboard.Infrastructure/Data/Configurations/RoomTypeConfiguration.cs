using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Infrastructure.Data.Configurations
{
    public class RoomTypeConfiguration : BaseEntityConfiguration<RoomType>
    {
        public override void Configure(EntityTypeBuilder<RoomType> builder)
        {
            base.Configure(builder);

            builder.ToTable("RoomTypes");

            // Properties
            builder.Property(rt => rt.HotelId)
                .IsRequired();

            builder.Property(rt => rt.TypeName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(rt => rt.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(rt => rt.MaxOccupancy)
                .IsRequired();

            builder.Property(rt => rt.Size)
                .HasColumnType("decimal(6,2)");

            builder.Property(rt => rt.Amenities)
                .HasMaxLength(2000); // JSON format

            builder.Property(rt => rt.ImageUrl)
                .HasMaxLength(500);

            builder.Property(rt => rt.SortOrder)
                .IsRequired()
                .HasDefaultValue(0);

            // Value object: BasePrice (Money)
            builder.OwnsOne(rt => rt.BasePrice, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(10,2)")
                    .HasColumnName("BasePriceAmount");

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("BasePriceCurrency")
                    .HasDefaultValue("USD");
            });

            // Relationships
            builder.HasOne(rt => rt.Hotel)
                .WithMany()
                .HasForeignKey(rt => rt.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(rt => rt.Rooms)
                .WithOne(r => r.RoomType)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Green Computing: Indexes
            builder.HasIndex(rt => new { rt.HotelId, rt.SortOrder })
                .HasDatabaseName("IX_RoomTypes_HotelId_SortOrder");
        }
    }
}
