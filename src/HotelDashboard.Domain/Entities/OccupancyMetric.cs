using System;

namespace HotelDashboard.Domain.Entities
{
    /// <summary>
    /// Occupancy metrics entity for dashboard analytics
    /// Green Computing: Pre-calculated metrics to reduce real-time computation
    /// </summary>
    public class OccupancyMetric : BaseEntity
    {
        public int HotelId { get; private set; }
        public DateTime MetricDate { get; private set; }
        public int TotalRooms { get; private set; }
        public int OccupiedRooms { get; private set; }
        public int AvailableRooms { get; private set; }
        public int OutOfOrderRooms { get; private set; }
        public decimal OccupancyRate { get; private set; }
        public decimal ADR { get; private set; } // Average Daily Rate
        public decimal RevPAR { get; private set; } // Revenue Per Available Room
        
        // Navigation properties
        public virtual Hotel Hotel { get; private set; } = null!;
        
        // Parameterless constructor for EF Core
        protected OccupancyMetric() : base() { }
        
        public OccupancyMetric(
            int hotelId,
            DateTime metricDate,
            int totalRooms,
            int occupiedRooms) : base()
        {
            SetHotelId(hotelId);
            SetMetricDate(metricDate);
            SetRoomCounts(totalRooms, occupiedRooms);
        }
        
        public void SetHotelId(int hotelId)
        {
            if (hotelId <= 0)
                throw new ArgumentException("Hotel ID must be positive", nameof(hotelId));
                
            HotelId = hotelId;
            MarkAsUpdated();
        }
        
        public void SetMetricDate(DateTime metricDate)
        {
            MetricDate = metricDate.Date;
            MarkAsUpdated();
        }
        
        public void SetRoomCounts(int totalRooms, int occupiedRooms, int outOfOrderRooms = 0)
        {
            if (totalRooms < 0)
                throw new ArgumentException("Total rooms cannot be negative", nameof(totalRooms));
            if (occupiedRooms < 0)
                throw new ArgumentException("Occupied rooms cannot be negative", nameof(occupiedRooms));
            if (occupiedRooms > totalRooms)
                throw new ArgumentException("Occupied rooms cannot exceed total rooms");
                
            TotalRooms = totalRooms;
            OccupiedRooms = occupiedRooms;
            OutOfOrderRooms = outOfOrderRooms;
            AvailableRooms = totalRooms - occupiedRooms - outOfOrderRooms;
            
            // Calculate occupancy rate
            OccupancyRate = totalRooms > 0 ? (decimal)occupiedRooms / totalRooms * 100 : 0;
            
            MarkAsUpdated();
        }
        
        public void SetFinancialMetrics(decimal adr, decimal revpar)
        {
            if (adr < 0)
                throw new ArgumentException("ADR cannot be negative", nameof(adr));
            if (revpar < 0)
                throw new ArgumentException("RevPAR cannot be negative", nameof(revpar));
                
            ADR = adr;
            RevPAR = revpar;
            MarkAsUpdated();
        }
        
        public override string ToString() => 
            $"{MetricDate:yyyy-MM-dd} - Occupancy: {OccupancyRate:F1}% ({OccupiedRooms}/{TotalRooms})";
    }
}