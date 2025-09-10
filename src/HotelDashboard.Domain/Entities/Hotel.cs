using System;
using System.Collections.Generic;
using System.Linq;
using HotelDashboard.Domain.ValueObjects;

namespace HotelDashboard.Domain.Entities
{
    /// <summary>
    /// Hotel aggregate root - Core business entity
    /// Implements Green Computing: Lazy loading and efficient collections
    /// </summary>
    public class Hotel : BaseEntity
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public Address Address { get; private set; }
        public ContactInfo ContactInfo { get; private set; }
        public int StarRating { get; private set; }
        public string? ImageUrl { get; private set; }
        
        // Green Computing: Use private backing fields with lazy initialization
        private readonly List<Room> _rooms = new();
        private readonly List<Booking> _bookings = new();
        private readonly List<Service> _services = new();
        
        // Read-only collections to prevent external modification
        public IReadOnlyCollection<Room> Rooms => _rooms.AsReadOnly();
        public IReadOnlyCollection<Booking> Bookings => _bookings.AsReadOnly();
        public IReadOnlyCollection<Service> Services => _services.AsReadOnly();
        
        // Parameterless constructor for EF Core
        protected Hotel() : base() { }
        
        public Hotel(
            string name,
            string description,
            Address address,
            ContactInfo contactInfo,
            int starRating,
            string? imageUrl = null) : base()
        {
            SetName(name);
            SetDescription(description);
            SetAddress(address);
            SetContactInfo(contactInfo);
            SetStarRating(starRating);
            ImageUrl = imageUrl;
        }
        
        // Business methods with validation
        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Hotel name cannot be empty", nameof(name));
            if (name.Length > 200)
                throw new ArgumentException("Hotel name cannot exceed 200 characters", nameof(name));
                
            Name = name.Trim();
            MarkAsUpdated();
        }
        
        public void SetDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Hotel description cannot be empty", nameof(description));
                
            Description = description.Trim();
            MarkAsUpdated();
        }
        
        public void SetAddress(Address address)
        {
            Address = address ?? throw new ArgumentNullException(nameof(address));
            MarkAsUpdated();
        }
        
        public void SetContactInfo(ContactInfo contactInfo)
        {
            ContactInfo = contactInfo ?? throw new ArgumentNullException(nameof(contactInfo));
            MarkAsUpdated();
        }
        
        public void SetStarRating(int starRating)
        {
            if (starRating < 1 || starRating > 5)
                throw new ArgumentException("Star rating must be between 1 and 5", nameof(starRating));
                
            StarRating = starRating;
            MarkAsUpdated();
        }
        
        public void UpdateImageUrl(string? imageUrl)
        {
            ImageUrl = imageUrl;
            MarkAsUpdated();
        }
        
        // Room management
        public void AddRoom(Room room)
        {
            if (room == null)
                throw new ArgumentNullException(nameof(room));
                
            if (_rooms.Any(r => r.RoomNumber == room.RoomNumber))
                throw new InvalidOperationException($"Room {room.RoomNumber} already exists");
                
            _rooms.Add(room);
            MarkAsUpdated();
        }
        
        public void RemoveRoom(Room room)
        {
            if (room == null)
                throw new ArgumentNullException(nameof(room));
                
            _rooms.Remove(room);
            MarkAsUpdated();
        }
        
        // Booking management
        public void AddBooking(Booking booking)
        {
            if (booking == null)
                throw new ArgumentNullException(nameof(booking));
                
            _bookings.Add(booking);
            MarkAsUpdated();
        }
        
        // Service management
        public void AddService(Service service)
        {
            if (service == null)
                throw new ArgumentNullException(nameof(service));
                
            _services.Add(service);
            MarkAsUpdated();
        }
        
        // Business logic methods
        public IEnumerable<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            var dateRange = new DateRange(checkIn, checkOut);
            
            return _rooms.Where(room => 
                room.IsActive && 
                room.Status == Enums.RoomStatus.Available &&
                !_bookings.Any(booking => 
                    booking.IsActive &&
                    booking.RoomBookings.Any(rb => rb.RoomId == room.Id) &&
                    booking.GetDateRange().OverlapsWith(dateRange)));
        }
        
        public decimal CalculateOccupancyRate(DateTime date)
        {
            var totalRooms = _rooms.Count(r => r.IsActive);
            if (totalRooms == 0) return 0;
            
            var occupiedRooms = _bookings.Count(b => 
                b.IsActive && 
                b.Status == Enums.BookingStatus.CheckedIn &&
                b.GetDateRange().Contains(date));
                
            return (decimal)occupiedRooms / totalRooms * 100;
        }
        
        public Money CalculateTotalRevenue(DateTime fromDate, DateTime toDate)
        {
            var dateRange = new DateRange(fromDate, toDate);
            
            var totalAmount = _bookings
                .Where(b => b.IsActive && dateRange.Contains(b.CreatedAt))
                .Sum(b => b.TotalAmount.Amount);
                
            return new Money(totalAmount);
        }
        
        public int GetTotalRooms() => _rooms.Count(r => r.IsActive);
        
        public int GetAvailableRoomsCount(DateTime date)
        {
            return GetAvailableRooms(date, date.AddDays(1)).Count();
        }
        
        public int GetOccupiedRoomsCount(DateTime date)
        {
            return _bookings.Count(b => 
                b.IsActive && 
                b.Status == Enums.BookingStatus.CheckedIn &&
                b.GetDateRange().Contains(date));
        }
        
        // Green Computing: Efficient data loading
        public void LoadRooms(IEnumerable<Room> rooms)
        {
            _rooms.Clear();
            _rooms.AddRange(rooms);
        }
        
        public void LoadBookings(IEnumerable<Booking> bookings)
        {
            _bookings.Clear();
            _bookings.AddRange(bookings);
        }
        
        public void LoadServices(IEnumerable<Service> services)
        {
            _services.Clear();
            _services.AddRange(services);
        }
        
        public override string ToString() => $"{Name} ({StarRating}⭐) - {Address.City}";
    }
}
