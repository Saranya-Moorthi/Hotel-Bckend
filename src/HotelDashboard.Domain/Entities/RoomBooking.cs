using System;
using HotelDashboard.Domain.ValueObjects;

namespace HotelDashboard.Domain.Entities
{
    /// <summary>
    /// Junction entity between Room and Booking
    /// Green Computing: Optimized for frequent queries and updates
    /// </summary>
    public class RoomBooking : BaseEntity
    {
        public int BookingId { get; private set; }
        public int RoomId { get; private set; }
        public Money RateAmount { get; private set; }
        public DateTime CheckInDate { get; private set; }
        public DateTime CheckOutDate { get; private set; }
        public string? Notes { get; private set; }
        
        // Navigation properties
        public virtual Booking Booking { get; private set; } = null!;
        public virtual Room Room { get; private set; } = null!;
        
        // Parameterless constructor for EF Core
        protected RoomBooking() : base() { }
        
        public RoomBooking(
            int bookingId,
            int roomId,
            Money rateAmount,
            DateTime checkInDate,
            DateTime checkOutDate) : base()
        {
            SetBookingId(bookingId);
            SetRoomId(roomId);
            SetRateAmount(rateAmount);
            SetDates(checkInDate, checkOutDate);
        }
        
        public void SetBookingId(int bookingId)
        {
            if (bookingId <= 0)
                throw new ArgumentException("Booking ID must be positive", nameof(bookingId));
                
            BookingId = bookingId;
            MarkAsUpdated();
        }
        
        public void SetRoomId(int roomId)
        {
            if (roomId <= 0)
                throw new ArgumentException("Room ID must be positive", nameof(roomId));
                
            RoomId = roomId;
            MarkAsUpdated();
        }
        
        public void SetRateAmount(Money rateAmount)
        {
            if (rateAmount.Amount <= 0)
                throw new ArgumentException("Rate amount must be positive", nameof(rateAmount));
                
            RateAmount = rateAmount;
            MarkAsUpdated();
        }
        
        public void SetDates(DateTime checkInDate, DateTime checkOutDate)
        {
            if (checkInDate >= checkOutDate)
                throw new ArgumentException("Check-in date must be before check-out date");
                
            CheckInDate = checkInDate.Date;
            CheckOutDate = checkOutDate.Date;
            MarkAsUpdated();
        }
        
        public void UpdateNotes(string? notes)
        {
            Notes = notes?.Trim();
            MarkAsUpdated();
        }
        
        // Business methods
        public DateRange GetDateRange() => new(CheckInDate, CheckOutDate);
        
        public int GetTotalNights() => (CheckOutDate - CheckInDate).Days;
        
        public Money CalculateTotalAmount() => RateAmount * GetTotalNights();
        
        public override string ToString() => 
            $"Room {Room?.RoomNumber} - {CheckInDate:MMM dd} to {CheckOutDate:MMM dd} ({RateAmount}/night)";
    }
}
