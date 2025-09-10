using System;
using System.Collections.Generic;
using System.Linq;
using HotelDashboard.Domain.Enums;
using HotelDashboard.Domain.ValueObjects;

namespace HotelDashboard.Domain.Entities
{
    /// <summary>
    /// Booking aggregate root with comprehensive business logic
    /// Green Computing: Optimized for frequent status updates and queries
    /// </summary>
    public class Booking : BaseEntity
    {
        public string BookingReference { get; private set; }
        public int HotelId { get; private set; }
        public int GuestId { get; private set; }
        public DateTime CheckInDate { get; private set; }
        public DateTime CheckOutDate { get; private set; }
        public int Adults { get; private set; }
        public int Children { get; private set; }
        public Money TotalAmount { get; private set; }
        public Money PaidAmount { get; private set; }
        public BookingStatus Status { get; private set; }
        public PaymentStatus PaymentStatus { get; private set; }
        public BookingSource Source { get; private set; }
        public string? SpecialRequests { get; private set; }
        public DateTime? CheckInTime { get; private set; }
        public DateTime? CheckOutTime { get; private set; }
        public string? Notes { get; private set; }
        public decimal? DiscountPercentage { get; private set; }
        public Money? DiscountAmount { get; private set; }
        
        // Navigation properties
        public virtual Hotel Hotel { get; private set; } = null!;
        public virtual Guest Guest { get; private set; } = null!;
        
        // Green Computing: Lazy-loaded collections
        private readonly List<RoomBooking> _roomBookings = new();
        private readonly List<GuestService> _guestServices = new();
        
        public IReadOnlyCollection<RoomBooking> RoomBookings => _roomBookings.AsReadOnly();
        public IReadOnlyCollection<GuestService> GuestServices => _guestServices.AsReadOnly();
        
        // Parameterless constructor for EF Core
        protected Booking() : base() { }
        
        public Booking(
            int hotelId,
            int guestId,
            DateTime checkInDate,
            DateTime checkOutDate,
            int adults,
            int children = 0,
            BookingSource source = BookingSource.Direct) : base()
        {
            BookingReference = GenerateBookingReference();
            SetHotelId(hotelId);
            SetGuestId(guestId);
            SetDates(checkInDate, checkOutDate);
            SetGuestCount(adults, children);
            Source = source;
            Status = BookingStatus.Pending;
            PaymentStatus = PaymentStatus.Pending;
            TotalAmount = Money.Zero();
            PaidAmount = Money.Zero();
        }
        
        // Business methods with validation
        public void SetHotelId(int hotelId)
        {
            if (hotelId <= 0)
                throw new ArgumentException("Hotel ID must be positive", nameof(hotelId));
                
            HotelId = hotelId;
            MarkAsUpdated();
        }
        
        public void SetGuestId(int guestId)
        {
            if (guestId <= 0)
                throw new ArgumentException("Guest ID must be positive", nameof(guestId));
                
            GuestId = guestId;
            MarkAsUpdated();
        }
        
        public void SetDates(DateTime checkInDate, DateTime checkOutDate)
        {
            if (checkInDate >= checkOutDate)
                throw new ArgumentException("Check-in date must be before check-out date");
            if (checkInDate < DateTime.Today)
                throw new ArgumentException("Check-in date cannot be in the past");
                
            CheckInDate = checkInDate.Date;
            CheckOutDate = checkOutDate.Date;
            MarkAsUpdated();
        }
        
        public void SetGuestCount(int adults, int children)
        {
            if (adults <= 0)
                throw new ArgumentException("At least one adult is required", nameof(adults));
            if (children < 0)
                throw new ArgumentException("Children count cannot be negative", nameof(children));
            if (adults + children > 10)
                throw new ArgumentException("Total guest count cannot exceed 10");
                
            Adults = adults;
            Children = children;
            MarkAsUpdated();
        }
        
        public void UpdateSpecialRequests(string? specialRequests)
        {
            SpecialRequests = specialRequests?.Trim();
            MarkAsUpdated();
        }
        
        public void UpdateNotes(string? notes)
        {
            Notes = notes?.Trim();
            MarkAsUpdated();
        }
        
        // Status management with business rules
        public void Confirm()
        {
            if (Status != BookingStatus.Pending)
                throw new InvalidOperationException($"Cannot confirm booking with status {Status}");
                
            Status = BookingStatus.Confirmed;
            MarkAsUpdated();
        }
        
        public void CheckIn(DateTime? checkInTime = null)
        {
            if (Status != BookingStatus.Confirmed)
                throw new InvalidOperationException($"Cannot check in booking with status {Status}");
            if (CheckInDate > DateTime.Today)
                throw new InvalidOperationException("Cannot check in before check-in date");
                
            Status = BookingStatus.CheckedIn;
            CheckInTime = checkInTime ?? DateTime.Now;
            
            // Update room status to occupied
            foreach (var roomBooking in _roomBookings)
            {
                roomBooking.Room?.ChangeStatus(RoomStatus.Occupied, $"Guest checked in - Booking {BookingReference}");
            }
            
            MarkAsUpdated();
        }
        
        public void CheckOut(DateTime? checkOutTime = null)
        {
            if (Status != BookingStatus.CheckedIn)
                throw new InvalidOperationException($"Cannot check out booking with status {Status}");
                
            Status = BookingStatus.CheckedOut;
            CheckOutTime = checkOutTime ?? DateTime.Now;
            
            // Update room status to cleaning
            foreach (var roomBooking in _roomBookings)
            {
                roomBooking.Room?.ChangeStatus(RoomStatus.Cleaning, $"Guest checked out - Booking {BookingReference}");
            }
            
            MarkAsUpdated();
        }
        
        public void Cancel(string? reason = null)
        {
            if (Status == BookingStatus.CheckedIn || Status == BookingStatus.CheckedOut)
                throw new InvalidOperationException($"Cannot cancel booking with status {Status}");
                
            Status = BookingStatus.Cancelled;
            
            if (!string.IsNullOrWhiteSpace(reason))
                UpdateNotes($"Cancelled: {reason}");
                
            // Handle refunds based on cancellation policy
            HandleCancellationRefund();
            
            MarkAsUpdated();
        }
        
        public void MarkAsNoShow()
        {
            if (Status != BookingStatus.Confirmed)
                throw new InvalidOperationException($"Cannot mark as no-show booking with status {Status}");
            if (CheckInDate >= DateTime.Today)
                throw new InvalidOperationException("Cannot mark as no-show before check-in date");
                
            Status = BookingStatus.NoShow;
            MarkAsUpdated();
        }
        
        // Room booking management
        public void AddRoomBooking(RoomBooking roomBooking)
        {
            if (roomBooking == null)
                throw new ArgumentNullException(nameof(roomBooking));
            if (Status == BookingStatus.CheckedOut || Status == BookingStatus.Cancelled)
                throw new InvalidOperationException("Cannot modify completed or cancelled booking");
                
            _roomBookings.Add(roomBooking);
            RecalculateTotalAmount();
            MarkAsUpdated();
        }
        
        public void RemoveRoomBooking(RoomBooking roomBooking)
        {
            if (roomBooking == null)
                throw new ArgumentNullException(nameof(roomBooking));
            if (Status == BookingStatus.CheckedIn)
                throw new InvalidOperationException("Cannot modify checked-in booking");
                
            _roomBookings.Remove(roomBooking);
            RecalculateTotalAmount();
            MarkAsUpdated();
        }
        
        // Service management
        public void AddGuestService(GuestService guestService)
        {
            if (guestService == null)
                throw new ArgumentNullException(nameof(guestService));
                
            _guestServices.Add(guestService);
            RecalculateTotalAmount();
            MarkAsUpdated();
        }
        
        // Payment management
        public void AddPayment(Money amount)
        {
            if (amount.Amount <= 0)
                throw new ArgumentException("Payment amount must be positive", nameof(amount));
            if (amount.Currency != TotalAmount.Currency)
                throw new ArgumentException("Payment currency must match booking currency");
                
            PaidAmount = PaidAmount + amount;
            UpdatePaymentStatus();
            MarkAsUpdated();
        }
        
        public void ProcessRefund(Money amount)
        {
            if (amount.Amount <= 0)
                throw new ArgumentException("Refund amount must be positive", nameof(amount));
            if (amount > PaidAmount)
                throw new ArgumentException("Refund amount cannot exceed paid amount");
                
            PaidAmount = PaidAmount - amount;
            UpdatePaymentStatus();
            MarkAsUpdated();
        }
        
        private void UpdatePaymentStatus()
        {
            if (PaidAmount.Amount == 0)
                PaymentStatus = PaymentStatus.Pending;
            else if (PaidAmount.Amount >= TotalAmount.Amount)
                PaymentStatus = PaymentStatus.Paid;
            else
                PaymentStatus = PaymentStatus.Partial;
        }
        
        // Discount management
        public void ApplyDiscount(decimal percentage, string? reason = null)
        {
            if (percentage < 0 || percentage > 100)
                throw new ArgumentException("Discount percentage must be between 0 and 100", nameof(percentage));
                
            DiscountPercentage = percentage;
            RecalculateTotalAmount();
            
            if (!string.IsNullOrWhiteSpace(reason))
                UpdateNotes($"Discount applied ({percentage}%): {reason}");
                
            MarkAsUpdated();
        }
        
        public void RemoveDiscount()
        {
            DiscountPercentage = null;
            DiscountAmount = null;
            RecalculateTotalAmount();
            MarkAsUpdated();
        }
        
        // Calculation methods
        private void RecalculateTotalAmount()
        {
            var roomTotal = new Money(_roomBookings.Sum(rb => rb.RateAmount.Amount * rb.GetDateRange().TotalDays));
            var serviceTotal = new Money(_guestServices.Sum(gs => gs.TotalAmount.Amount));
            var subtotal = roomTotal + serviceTotal;
            
            if (DiscountPercentage.HasValue && DiscountPercentage.Value > 0)
            {
                DiscountAmount = subtotal * (DiscountPercentage.Value / 100);
                TotalAmount = subtotal - DiscountAmount;
            }
            else
            {
                DiscountAmount = Money.Zero();
                TotalAmount = subtotal;
            }
            
            UpdatePaymentStatus();
        }
        
        // Business logic methods
        public DateRange GetDateRange() => new(CheckInDate, CheckOutDate);
        
        public int GetTotalNights() => (CheckOutDate - CheckInDate).Days;
        
        public int GetTotalGuests() => Adults + Children;
        
        public Money GetOutstandingBalance() => TotalAmount - PaidAmount;
        
        public bool IsFullyPaid() => PaidAmount.Amount >= TotalAmount.Amount;
        
        public bool CanModify() => Status == BookingStatus.Pending || Status == BookingStatus.Confirmed;
        
        public bool CanCancel() => Status != BookingStatus.CheckedOut && Status != BookingStatus.Cancelled;
        
        // Analytics methods
        public Money GetRoomRevenue()
        {
            return new Money(_roomBookings.Sum(rb => rb.RateAmount.Amount * rb.GetDateRange().TotalDays));
        }
        
        public Money GetServiceRevenue()
        {
            return new Money(_guestServices.Sum(gs => gs.TotalAmount.Amount));
        }
        
        public decimal GetAverageRoomRate()
        {
            var totalNights = GetTotalNights();
            if (totalNights == 0) return 0;
            
            return GetRoomRevenue().Amount / totalNights;
        }
        
        // Cancellation policy
        private void HandleCancellationRefund()
        {
            if (PaidAmount.Amount == 0) return;
            
            var daysUntilCheckIn = (CheckInDate - DateTime.Today).Days;
            var refundPercentage = daysUntilCheckIn switch
            {
                >= 7 => 100m,  // Full refund if cancelled 7+ days before
                >= 3 => 50m,   // 50% refund if cancelled 3-6 days before
                >= 1 => 25m,   // 25% refund if cancelled 1-2 days before
                _ => 0m        // No refund if cancelled on check-in day
            };
            
            if (refundPercentage > 0)
            {
                var refundAmount = PaidAmount * (refundPercentage / 100);
                PaymentStatus = PaymentStatus.Refunded;
                UpdateNotes($"Refund processed: {refundPercentage}% of paid amount");
            }
        }
        
        // Helper methods
        private static string GenerateBookingReference()
        {
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            return $"HTL{timestamp}{random}";
        }
        
        // Green Computing: Efficient data loading
        public void LoadRoomBookings(IEnumerable<RoomBooking> roomBookings)
        {
            _roomBookings.Clear();
            _roomBookings.AddRange(roomBookings);
            RecalculateTotalAmount();
        }
        
        public void LoadGuestServices(IEnumerable<GuestService> guestServices)
        {
            _guestServices.Clear();
            _guestServices.AddRange(guestServices);
            RecalculateTotalAmount();
        }
        
        public override string ToString() => 
            $"{BookingReference} - {Guest?.Name.FullName} ({CheckInDate:MMM dd} - {CheckOutDate:MMM dd}) [{Status}]";
    }
}