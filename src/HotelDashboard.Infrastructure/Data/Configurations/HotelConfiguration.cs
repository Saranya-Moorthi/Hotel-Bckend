using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Infrastructure.Data.Configurations
{
    public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
    {
        public void Configure(EntityTypeBuilder<Hotel> builder)
        {
            builder.ToTable("Hotels");
            builder.HasKey(h => h.Id);
            
            builder.Property(h => h.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(h => h.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(h => h.StarRating)
                .IsRequired();

            builder.Property(h => h.ImageUrl)
                .HasMaxLength(500);

            // Audit fields
            builder.Property(h => h.CreatedAt)
                .IsRequired();

            builder.Property(h => h.UpdatedAt);

            builder.Property(h => h.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(h => h.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(h => h.DeletedAt);

            builder.Property(h => h.RowVersion)
                .IsRowVersion();

            // Value object: Address (simplified)
            builder.OwnsOne(h => h.Address, address =>
            {
                address.Property(a => a.Street)
                    .HasMaxLength(500)
                    .HasColumnName("AddressStreet");

                address.Property(a => a.City)
                    .HasMaxLength(100)
                    .HasColumnName("AddressCity");

                address.Property(a => a.State)
                    .HasMaxLength(100)
                    .HasColumnName("AddressState");

                address.Property(a => a.Country)
                    .HasMaxLength(100)
                    .HasColumnName("AddressCountry");

                address.Property(a => a.PostalCode)
                    .HasMaxLength(20)
                    .HasColumnName("AddressPostalCode");
            });

            // Value object: ContactInfo (simplified)
            builder.OwnsOne(h => h.ContactInfo, contact =>
            {
                contact.Property(c => c.Email)
                    .HasMaxLength(100)
                    .HasColumnName("ContactEmail");

                contact.Property(c => c.Phone)
                    .HasMaxLength(20)
                    .HasColumnName("ContactPhone");

                contact.Property(c => c.Website)
                    .HasMaxLength(200)
                    .HasColumnName("ContactWebsite");
            });

            // Indexes
            builder.HasIndex(h => h.Name);
            builder.HasIndex(h => h.IsActive);
            builder.HasIndex(h => h.IsDeleted);
        }
    }
}
