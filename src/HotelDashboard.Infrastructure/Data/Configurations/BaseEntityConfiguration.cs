using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Infrastructure.Data.Configurations
{
    public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            // Primary key
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            // Audit fields - Green Computing: Indexed for efficient queries
            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(e => e.UpdatedAt)
                .IsRequired(false);

            builder.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // Soft delete fields
            builder.Property(e => e.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(e => e.DeletedAt)
                .IsRequired(false);

            // Concurrency token
            builder.Property(e => e.RowVersion)
                .IsRowVersion();

            // Green Computing: Indexes for common queries
            builder.HasIndex(e => e.CreatedAt)
                .HasDatabaseName($"IX_{typeof(T).Name}_CreatedAt");

            builder.HasIndex(e => e.IsActive)
                .HasDatabaseName($"IX_{typeof(T).Name}_IsActive");

            builder.HasIndex(e => e.IsDeleted)
                .HasDatabaseName($"IX_{typeof(T).Name}_IsDeleted");
        }
    }
}
