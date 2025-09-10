using System;
using System.Collections.Generic;
using System.Linq;
using HotelDashboard.Domain.Enums;
using HotelDashboard.Domain.ValueObjects;

namespace HotelDashboard.Domain.Entities
{
    /// <summary>
    /// Room entity with availability and pricing logic
    /// Green Computing: Optimized status tracking and efficient queries
    /// </summary>
    public class Room : BaseEntity
    {
        public int HotelId { get; private set; }
        public int RoomTypeId { get; private set; }
        public string RoomNumber { get; private set; }
        public int Floor { get; private set; }
        public RoomStatus Status { get; private set; }
        public string? Notes { get; private set; }
        public DateTime? LastCleanedAt { get; private set; }
        public DateTime? LastMaintenanceAt { get; private set; }
        
        // Navigation properties
        public virtual Hotel Hotel { get; private set; } = null!;
        public virtual RoomType RoomType { get; private set; } = null!;
        
        // Green Computing: Lazy-loaded collections
        private readonly List<RoomBooking> _roomBookings = new();
        public IReadOnlyCollection<RoomBooking> RoomBookings => _roomBookings.AsReadOnly();
        
        // Parameterless constructor for EF Core
        protected Room() : base() { }
        
        public Room(
            int hotelId,
            int roomTypeId,
            string roomNumber,
            int floor) : base()
        {
            SetHotelId(hotelId);
            SetRoomTypeId(roomTypeId);
            SetRoomNumber(roomNumber);
            SetFloor(floor);
            Status = RoomStatus.Available;
        }
        
        // Business methods with validation
        public void SetHotelId(int hotelId)
        {
            if (hotelId <= 0)
                throw new ArgumentException("Hotel ID must be positive", nameof(hotelId));
                
            HotelId = hotelId;
            MarkAsUpdated();
        }
        
        public void SetRoomTypeId(int roomTypeId)
        {
            if (roomTypeId <= 0)
                throw new ArgumentException("Room type ID must be positive", nameof(roomTypeId));
                
            RoomTypeId = roomTypeId;
            MarkAsUpdated();
        }
        
        public void SetRoomNumber(string roomNumber)
        {
            if (string.IsNullOrWhiteSpace(roomNumber))
                throw new ArgumentException("Room number cannot be empty", nameof(roomNumber));
            if (roomNumber.Length > 20)
                throw new ArgumentException("Room number cannot exceed 20 characters", nameof(roomNumber));
                
            RoomNumber = roomNumber.Trim();
            MarkAsUpdated();
        }
        
        public void SetFloor(int floor)
        {
            if (floor < 0)
                throw new ArgumentException("Floor cannot be negative", nameof(floor));
                
            Floor = floor;
            MarkAsUpdated();
        }
        
        public void UpdateNotes(string? notes)
        {
            Notes = notes?.Trim();
            MarkAsUpdated();
        }
        
        // Status management with business rules
        public void ChangeStatus(RoomStatus newStatus, string? reason = null)
        {
            if (Status == newStatus)
                return;
                
            ValidateStatusTransition(Status, newStatus);
            
            var oldStatus = Status;
            Status = newStatus;
            
            // Handle specific status changes
            switch (newStatus)
            {
                case RoomStatus.Cleaning:
                    LastCleanedAt = DateTime.UtcNow;
                    break;
                case RoomStatus.Maintenance:
                case RoomStatus.OutOfOrder:
                    LastMaintenanceAt = DateTime.UtcNow;
                    break;
                case RoomStatus.Available:
                    // Room is ready for booking
                    break;
            }
            
            if (!string.IsNullOrWhiteSpace(reason))
                UpdateNotes($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} - Status changed from {oldStatus} to {newStatus}: {reason}");
            
            MarkAsUpdated();
        }
        
        private static void ValidateStatusTransition(RoomStatus from, RoomStatus to)
        {
            // Define valid transitions
            var validTransitions = new Dictionary<RoomStatus, RoomStatus[]>
            {
                [RoomStatus.Available] = new[] { RoomStatus.Occupied, RoomStatus.Maintenance, RoomStatus.Cleaning, RoomStatus.Reserved },
                [RoomStatus.Occupied] = new[] { RoomStatus.Cleaning, RoomStatus.Available, RoomStatus.Maintenance },
                [RoomStatus.Cleaning] = new[] { RoomStatus.Available, RoomStatus.Maintenance },
                [RoomStatus.Maintenance] = new[] { RoomStatus.Available, RoomStatus.OutOfOrder },
                [RoomStatus.OutOfOrder] = new[] { RoomStatus.Maintenance },
                [RoomStatus.Reserved] = new[] { RoomStatus.Occupied, RoomStatus.Available }
            };
            
            if (!validTransitions.ContainsKey(from) || !validTransitions[from].Contains(to))
            {
                throw new InvalidOperationException($"Invalid status transition from {from} to {to}");
            }
        }
        
        // Availability checking
        public bool IsAvailable() => Status == RoomStatus.Available && IsActive;
        
        public bool IsAvailableForPeriod(DateTime checkIn, DateTime checkOut)
        {
            if (!IsAvailable())
                return false;
                
            var dateRange = new DateRange(checkIn, checkOut);
            
            // Check if room has any overlapping bookings
            return !_roomBookings.Any(rb => 
                rb.Booking.IsActive &&
                rb.Booking.Status != BookingStatus.Cancelled &&
                rb.GetDateRange().OverlapsWith(dateRange));
        }
        
        public bool IsOccupiedOn(DateTime date)
        {
            return _roomBookings.Any(rb =>
                rb.Booking.IsActive &&
                rb.Booking.Status == BookingStatus.CheckedIn &&
                rb.GetDateRange().Contains(date));
        }
        
        // Pricing logic
        public Money GetBasePrice()
        {
            return RoomType?.BasePrice ?? Money.Zero();
        }
        
        public Money CalculatePrice(DateTime checkIn, DateTime checkOut, decimal? discountPercentage = null)
        {
            var dateRange = new DateRange(checkIn, checkOut);
            var basePrice = GetBasePrice();
            var totalPrice = basePrice * dateRange.TotalDays;
            
            if (discountPercentage.HasValue && discountPercentage.Value > 0)
            {
                var discount = totalPrice * (discountPercentage.Value / 100);
                totalPrice = totalPrice - discount;
            }
            
            return totalPrice;
        }
        
        // Green Computing: Efficient data loading
        public void LoadRoomBookings(IEnumerable<RoomBooking> roomBookings)
        {
            _roomBookings.Clear();
            _roomBookings.AddRange(roomBookings);
        }
        
        public override string ToString() => $"Room {RoomNumber} - Floor {Floor} ({Status})";
    }
}
