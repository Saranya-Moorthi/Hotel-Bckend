using System;
using System.Collections.Generic;
using System.Linq;
using HotelDashboard.Domain.Enums;
using HotelDashboard.Domain.ValueObjects;

namespace HotelDashboard.Domain.Entities
{
    /// <summary>
    /// Guest entity with loyalty program and booking history
    /// Green Computing: Optimized for frequent queries and analytics
    /// </summary>
    public class Guest : BaseEntity
    {
        public PersonName Name { get; private set; }
        public string Email { get; private set; }
        public string? Phone { get; private set; }
        public DateTime? DateOfBirth { get; private set; }
        public string? Nationality { get; private set; }
        public string? IdDocument { get; private set; }
        public Address? Address { get; private set; }
        public LoyaltyLevel LoyaltyLevel { get; private set; }
        public int TotalStays { get; private set; }
        public Money TotalSpent { get; private set; }
        public DateTime? LastStayDate { get; private set; }
        public string? Preferences { get; private set; } // JSON format
        public string? SpecialRequests { get; private set; }
        
        // Green Computing: Lazy-loaded collections
        private readonly List<Booking> _bookings = new();
        public IReadOnlyCollection<Booking> Bookings => _bookings.AsReadOnly();
        
        // Parameterless constructor for EF Core
        protected Guest() : base() { }
        
        public Guest(
            PersonName name,
            string email,
            string? phone = null,
            DateTime? dateOfBirth = null,
            string? nationality = null) : base()
        {
            SetName(name);
            SetEmail(email);
            Phone = phone?.Trim();
            DateOfBirth = dateOfBirth;
            Nationality = nationality?.Trim();
            LoyaltyLevel = LoyaltyLevel.Bronze;
            TotalStays = 0;
            TotalSpent = Money.Zero();
        }
        
        // Business methods with validation
        public void SetName(PersonName name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            MarkAsUpdated();
        }
        
        public void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty", nameof(email));
            if (!IsValidEmail(email))
                throw new ArgumentException("Invalid email format", nameof(email));
                
            Email = email.Trim().ToLowerInvariant();
            MarkAsUpdated();
        }
        
        public void SetPhone(string? phone)
        {
            Phone = phone?.Trim();
            MarkAsUpdated();
        }
        
        public void SetDateOfBirth(DateTime? dateOfBirth)
        {
            if (dateOfBirth.HasValue)
            {
                if (dateOfBirth.Value > DateTime.Today)
                    throw new ArgumentException("Date of birth cannot be in the future", nameof(dateOfBirth));
                if (dateOfBirth.Value < DateTime.Today.AddYears(-120))
                    throw new ArgumentException("Invalid date of birth", nameof(dateOfBirth));
            }
            
            DateOfBirth = dateOfBirth;
            MarkAsUpdated();
        }
        
        public void SetNationality(string? nationality)
        {
            Nationality = nationality?.Trim();
            MarkAsUpdated();
        }
        
        public void SetIdDocument(string? idDocument)
        {
            IdDocument = idDocument?.Trim();
            MarkAsUpdated();
        }
        
        public void SetAddress(Address? address)
        {
            Address = address;
            MarkAsUpdated();
        }
        
        public void UpdatePreferences(string? preferences)
        {
            Preferences = preferences?.Trim();
            MarkAsUpdated();
        }
        
        public void UpdateSpecialRequests(string? specialRequests)
        {
            SpecialRequests = specialRequests?.Trim();
            MarkAsUpdated();
        }
        
        // Loyalty program management
        public void UpdateLoyaltyLevel()
        {
            var newLevel = CalculateLoyaltyLevel();
            if (newLevel != LoyaltyLevel)
            {
                LoyaltyLevel = newLevel;
                MarkAsUpdated();
            }
        }
        
        private LoyaltyLevel CalculateLoyaltyLevel()
        {
            return TotalStays switch
            {
                >= 50 => LoyaltyLevel.Diamond,
                >= 25 => LoyaltyLevel.Platinum,
                >= 10 => LoyaltyLevel.Gold,
                >= 3 => LoyaltyLevel.Silver,
                _ => LoyaltyLevel.Bronze
            };
        }
        
        public decimal GetLoyaltyDiscount()
        {
            return LoyaltyLevel switch
            {
                LoyaltyLevel.Diamond => 20m,
                LoyaltyLevel.Platinum => 15m,
                LoyaltyLevel.Gold => 10m,
                LoyaltyLevel.Silver => 5m,
                LoyaltyLevel.Bronze => 0m,
                _ => 0m
            };
        }
        
        // Booking management
        public void AddBooking(Booking booking)
        {
            if (booking == null)
                throw new ArgumentNullException(nameof(booking));
                
            _bookings.Add(booking);
            
            // Update guest statistics
            if (booking.Status == BookingStatus.CheckedOut)
            {
                TotalStays++;
                TotalSpent = TotalSpent + booking.TotalAmount;
                LastStayDate = booking.CheckOutDate;
                UpdateLoyaltyLevel();
            }
            
            MarkAsUpdated();
        }
        
        // Analytics and business intelligence
        public int GetAge()
        {
            if (!DateOfBirth.HasValue)
                return 0;
                
            var today = DateTime.Today;
            var age = today.Year - DateOfBirth.Value.Year;
            
            if (DateOfBirth.Value.Date > today.AddYears(-age))
                age--;
                
            return age;
        }
        
        public Money CalculateAverageSpending()
        {
            if (TotalStays == 0)
                return Money.Zero();
                
            return TotalSpent / TotalStays;
        }
        
        public IEnumerable<Booking> GetBookingHistory()
        {
            return _bookings.OrderByDescending(b => b.CreatedAt);
        }
        
        public IEnumerable<Booking> GetUpcomingBookings()
        {
            var today = DateTime.Today;
            return _bookings
                .Where(b => b.IsActive && 
                           b.Status != BookingStatus.CheckedOut && 
                           b.Status != BookingStatus.Cancelled &&
                           b.CheckInDate >= today)
                .OrderBy(b => b.CheckInDate);
        }
        
        public IEnumerable<Booking> GetActiveBookings()
        {
            return _bookings
                .Where(b => b.IsActive && b.Status == BookingStatus.CheckedIn);
        }
        
        public bool HasBookingConflict(DateTime checkIn, DateTime checkOut)
        {
            var newBookingRange = new DateRange(checkIn, checkOut);
            
            return _bookings.Any(b => 
                b.IsActive && 
                b.Status != BookingStatus.CheckedOut &&
                b.Status != BookingStatus.Cancelled &&
                b.GetDateRange().OverlapsWith(newBookingRange));
        }
        
        // Green Computing: Efficient data loading
        public void LoadBookings(IEnumerable<Booking> bookings)
        {
            _bookings.Clear();
            _bookings.AddRange(bookings);
            
            // Recalculate statistics
            TotalStays = _bookings.Count(b => b.Status == BookingStatus.CheckedOut);
            TotalSpent = new Money(_bookings
                .Where(b => b.Status == BookingStatus.CheckedOut)
                .Sum(b => b.TotalAmount.Amount));
            LastStayDate = _bookings
                .Where(b => b.Status == BookingStatus.CheckedOut)
                .OrderByDescending(b => b.CheckOutDate)
                .FirstOrDefault()?.CheckOutDate;
                
            UpdateLoyaltyLevel();
        }
        
        // Helper methods
        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        
        public bool IsVip() => LoyaltyLevel >= LoyaltyLevel.Gold;
        
        public bool IsRegularGuest() => TotalStays >= 3;
        
        public override string ToString() => $"{Name.FullName} ({LoyaltyLevel}) - {Email}";
    }
}