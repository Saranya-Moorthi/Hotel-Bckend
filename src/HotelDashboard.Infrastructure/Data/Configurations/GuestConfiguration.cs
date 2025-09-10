using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Infrastructure.Data.Configurations
{
    public class GuestConfiguration : BaseEntityConfiguration<Guest>
    {
        public override void Configure(EntityTypeBuilder<Guest> builder)
        {
            base.Configure(builder);

            builder.ToTable("Guests");

            // Value object: PersonName
            builder.OwnsOne(g => g.Name, name =>
            {
                name.Property(n => n.FirstName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("FirstName");

                name.Property(n => n.LastName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("LastName");

                name.Property(n => n.MiddleName)
                    .HasMaxLength(100)
                    .HasColumnName("MiddleName");
            });

            // Properties
            builder.Property(g => g.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(g => g.Phone)
                .HasMaxLength(20);

            builder.Property(g => g.DateOfBirth)
                .HasColumnType("date");

            builder.Property(g => g.Nationality)
                .HasMaxLength(100);

            builder.Property(g => g.IdDocument)
                .HasMaxLength(50);

            builder.Property(g => g.LoyaltyLevel)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(g => g.TotalStays)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(g => g.LastStayDate)
                .HasColumnType("date");

            builder.Property(g => g.Preferences)
                .HasMaxLength(2000); // JSON format

            builder.Property(g => g.SpecialRequests)
                .HasMaxLength(1000);

            // Value object: Address
            builder.OwnsOne(g => g.Address, address =>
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

            // Value object: TotalSpent (Money)
            builder.OwnsOne(g => g.TotalSpent, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(12,2)")
                    .HasColumnName("TotalSpentAmount")
                    .HasDefaultValue(0);

                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("TotalSpentCurrency")
                    .HasDefaultValue("USD");
            });

            // Relationships
            builder.HasMany(g => g.Bookings)
                .WithOne(b => b.Guest)
                .HasForeignKey(b => b.GuestId)
                .OnDelete(DeleteBehavior.Restrict);

            // Constraints and Indexes
            builder.HasIndex(g => g.Email)
                .IsUnique()
                .HasDatabaseName("IX_Guests_Email");

            builder.HasIndex(g => g.Phone)
                .HasDatabaseName("IX_Guests_Phone");

            builder.HasIndex(g => g.LoyaltyLevel)
                .HasDatabaseName("IX_Guests_LoyaltyLevel");
        }
    }
}