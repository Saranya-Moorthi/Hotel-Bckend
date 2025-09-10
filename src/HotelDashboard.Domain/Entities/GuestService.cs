using System;
using HotelDashboard.Domain.ValueObjects;

namespace HotelDashboard.Domain.Entities
{
    /// <summary>
    /// Junction entity for services used by guests
    /// </summary>
    public class GuestService : BaseEntity
    {
        public int BookingId { get; private set; }
        public int ServiceId { get; private set; }
        public int Quantity { get; private set; }
        public Money UnitPrice { get; private set; }
        public Money TotalAmount { get; private set; }
        public DateTime ServiceDate { get; private set; }
        public string? Notes { get; private set; }
        
        // Navigation properties
        public virtual Booking Booking { get; private set; } = null!;
        public virtual Service Service { get; private set; } = null!;
        
        // Parameterless constructor for EF Core
        protected GuestService() : base() { }
        
        public GuestService(
            int bookingId,
            int serviceId,
            int quantity,
            Money unitPrice,
            DateTime serviceDate) : base()
        {
            SetBookingId(bookingId);
            SetServiceId(serviceId);
            SetQuantity(quantity);
            SetUnitPrice(unitPrice);
            SetServiceDate(serviceDate);
            CalculateTotalAmount();
        }
        
        public void SetBookingId(int bookingId)
        {
            if (bookingId <= 0)
                throw new ArgumentException("Booking ID must be positive", nameof(bookingId));
                
            BookingId = bookingId;
            MarkAsUpdated();
        }
        
        public void SetServiceId(int serviceId)
        {
            if (serviceId <= 0)
                throw new ArgumentException("Service ID must be positive", nameof(serviceId));
                
            ServiceId = serviceId;
            MarkAsUpdated();
        }
        
        public void SetQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive", nameof(quantity));
                
            Quantity = quantity;
            CalculateTotalAmount();
            MarkAsUpdated();
        }
        
        public void SetUnitPrice(Money unitPrice)
        {
            if (unitPrice.Amount < 0)
                throw new ArgumentException("Unit price cannot be negative", nameof(unitPrice));
                
            UnitPrice = unitPrice;
            CalculateTotalAmount();
            MarkAsUpdated();
        }
        
        public void SetServiceDate(DateTime serviceDate)
        {
            ServiceDate = serviceDate.Date;
            MarkAsUpdated();
        }
        
        public void UpdateNotes(string? notes)
        {
            Notes = notes?.Trim();
            MarkAsUpdated();
        }
        
        private void CalculateTotalAmount()
        {
            TotalAmount = UnitPrice * Quantity;
        }
        
        public override string ToString() => 
            $"{Service?.ServiceName} x{Quantity} = {TotalAmount} ({ServiceDate:MMM dd})";
    }
}
