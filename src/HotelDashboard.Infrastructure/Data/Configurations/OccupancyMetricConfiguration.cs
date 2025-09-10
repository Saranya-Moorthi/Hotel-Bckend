using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Infrastructure.Data.Configurations
{
    public class OccupancyMetricConfiguration : BaseEntityConfiguration<OccupancyMetric>
    {
        public override void Configure(EntityTypeBuilder<OccupancyMetric> builder)
        {
            base.Configure(builder);

            builder.ToTable("OccupancyMetrics");

            // Properties
            builder.Property(om => om.HotelId)
                .IsRequired();

            builder.Property(om => om.MetricDate)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(om => om.TotalRooms)
                .IsRequired();

            builder.Property(om => om.OccupiedRooms)
                .IsRequired();

            builder.Property(om => om.AvailableRooms)
                .IsRequired();

            builder.Property(om => om.OutOfOrderRooms)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(om => om.OccupancyRate)
                .IsRequired()
                .HasColumnType("decimal(5,2)");

            builder.Property(om => om.ADR)
                .IsRequired()
                .HasColumnType("decimal(10,2)")
                .HasDefaultValue(0);

            builder.Property(om => om.RevPAR)
                .IsRequired()
                .HasColumnType("decimal(10,2)")
                .HasDefaultValue(0);

            // Relationships
            builder.HasOne(om => om.Hotel)
                .WithMany()
                .HasForeignKey(om => om.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique constraint - one metric per hotel per date
            builder.HasIndex(om => new { om.HotelId, om.MetricDate })
                .IsUnique()
                .HasDatabaseName("IX_OccupancyMetrics_HotelId_MetricDate");

            // Green Computing: Index for trend analysis
            builder.HasIndex(om => om.MetricDate)
                .HasDatabaseName("IX_OccupancyMetrics_MetricDate");
        }
    }
}