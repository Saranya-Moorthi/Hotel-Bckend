using System;
using HotelDashboard.Domain.Enums;
using HotelDashboard.Domain.ValueObjects;

namespace HotelDashboard.Domain.Entities
{
    /// <summary>
    /// Revenue tracking entity for analytics and reporting
    /// Green Computing: Optimized for bulk operations and analytics
    /// </summary>
    public class RevenueRecord : BaseEntity
    {
        public int HotelId { get; private set; }
        public int? BookingId { get; private set; }
        public DateTime RevenueDate { get; private set; }
        public Money RoomRevenue { get; private set; }
        public Money ServiceRevenue { get; private set; }
        public Money TaxAmount { get; private set; }
        public Money DiscountAmount { get; private set; }
        public Money NetRevenue { get; private set; }
        public RevenueType RevenueType { get; private set; }
        public string? Description { get; private set; }
        
        // Navigation properties
        public virtual Hotel Hotel { get; private set; } = null!;
        public virtual Booking? Booking { get; private set; }
        
        // Parameterless constructor for EF Core
        protected RevenueRecord() : base() { }
        
        public RevenueRecord(
            int hotelId,
            DateTime revenueDate,
            Money roomRevenue,
            Money serviceRevenue,
            RevenueType revenueType,
            int? bookingId = null) : base()
        {
            SetHotelId(hotelId);
            BookingId = bookingId;
            SetRevenueDate(revenueDate);
            SetRevenueAmounts(roomRevenue, serviceRevenue);
            RevenueType = revenueType;
            TaxAmount = Money.Zero();
            DiscountAmount = Money.Zero();
        }
        
        public void SetHotelId(int hotelId)
        {
            if (hotelId <= 0)
                throw new ArgumentException("Hotel ID must be positive", nameof(hotelId));
                
            HotelId = hotelId;
            MarkAsUpdated();
        }
        
        public void SetRevenueDate(DateTime revenueDate)
        {
            RevenueDate = revenueDate.Date;
            MarkAsUpdated();
        }
        
        public void SetRevenueAmounts(Money roomRevenue, Money serviceRevenue)
        {
            RoomRevenue = roomRevenue;
            ServiceRevenue = serviceRevenue;
            CalculateNetRevenue();
            MarkAsUpdated();
        }
        
        public void SetTaxAmount(Money taxAmount)
        {
            if (taxAmount.Amount < 0)
                throw new ArgumentException("Tax amount cannot be negative", nameof(taxAmount));
                
            TaxAmount = taxAmount;
            CalculateNetRevenue();
            MarkAsUpdated();
        }
        
        public void SetDiscountAmount(Money discountAmount)
        {
            if (discountAmount.Amount < 0)
                throw new ArgumentException("Discount amount cannot be negative", nameof(discountAmount));
                
            DiscountAmount = discountAmount;
            CalculateNetRevenue();
            MarkAsUpdated();
        }
        
        public void UpdateDescription(string? description)
        {
            Description = description?.Trim();
            MarkAsUpdated();
        }
        
        private void CalculateNetRevenue()
        {
            NetRevenue = RoomRevenue + ServiceRevenue - DiscountAmount + TaxAmount;
        }
        
        public Money GetGrossRevenue() => RoomRevenue + ServiceRevenue;
        
        public override string ToString() => 
            $"{RevenueDate:yyyy-MM-dd} - {RevenueType}: {NetRevenue}";
    }
}
