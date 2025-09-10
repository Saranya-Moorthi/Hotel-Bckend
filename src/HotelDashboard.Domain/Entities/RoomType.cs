using System;
using System.Collections.Generic;
using System.Linq;
using HotelDashboard.Domain.ValueObjects;

namespace HotelDashboard.Domain.Entities
{
    /// <summary>
    /// Room type entity defining room categories and pricing
    /// </summary>
    public class RoomType : BaseEntity
    {
        public int HotelId { get; private set; }
        public string TypeName { get; private set; }
        public string Description { get; private set; }
        public int MaxOccupancy { get; private set; }
        public Money BasePrice { get; private set; }
        public decimal? Size { get; private set; } // Square meters
        public string? Amenities { get; private set; } // JSON format
        public string? ImageUrl { get; private set; }
        public int SortOrder { get; private set; }
        
        // Navigation properties
        public virtual Hotel Hotel { get; private set; } = null!;
        
        private readonly List<Room> _rooms = new();
        public IReadOnlyCollection<Room> Rooms => _rooms.AsReadOnly();
        
        // Parameterless constructor for EF Core
        protected RoomType() : base() { }
        
        public RoomType(
            int hotelId,
            string typeName,
            string description,
            int maxOccupancy,
            Money basePrice,
            decimal? size = null,
            string? amenities = null) : base()
        {
            SetHotelId(hotelId);
            SetTypeName(typeName);
            SetDescription(description);
            SetMaxOccupancy(maxOccupancy);
            SetBasePrice(basePrice);
            Size = size;
            Amenities = amenities;
            SortOrder = 0;
        }
        
        public void SetHotelId(int hotelId)
        {
            if (hotelId <= 0)
                throw new ArgumentException("Hotel ID must be positive", nameof(hotelId));
                
            HotelId = hotelId;
            MarkAsUpdated();
        }
        
        public void SetTypeName(string typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("Type name cannot be empty", nameof(typeName));
            if (typeName.Length > 100)
                throw new ArgumentException("Type name cannot exceed 100 characters", nameof(typeName));
                
            TypeName = typeName.Trim();
            MarkAsUpdated();
        }
        
        public void SetDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty", nameof(description));
                
            Description = description.Trim();
            MarkAsUpdated();
        }
        
        public void SetMaxOccupancy(int maxOccupancy)
        {
            if (maxOccupancy <= 0)
                throw new ArgumentException("Max occupancy must be positive", nameof(maxOccupancy));
            if (maxOccupancy > 10)
                throw new ArgumentException("Max occupancy cannot exceed 10", nameof(maxOccupancy));
                
            MaxOccupancy = maxOccupancy;
            MarkAsUpdated();
        }
        
        public void SetBasePrice(Money basePrice)
        {
            if (basePrice.Amount <= 0)
                throw new ArgumentException("Base price must be positive", nameof(basePrice));
                
            BasePrice = basePrice;
            MarkAsUpdated();
        }
        
        public void UpdateSize(decimal? size)
        {
            if (size.HasValue && size.Value <= 0)
                throw new ArgumentException("Size must be positive", nameof(size));
                
            Size = size;
            MarkAsUpdated();
        }
        
        public void UpdateAmenities(string? amenities)
        {
            Amenities = amenities?.Trim();
            MarkAsUpdated();
        }
        
        public void UpdateImageUrl(string? imageUrl)
        {
            ImageUrl = imageUrl?.Trim();
            MarkAsUpdated();
        }
        
        public void UpdateSortOrder(int sortOrder)
        {
            if (sortOrder < 0)
                throw new ArgumentException("Sort order cannot be negative", nameof(sortOrder));
                
            SortOrder = sortOrder;
            MarkAsUpdated();
        }
        
        // Business methods
        public Money CalculatePriceForDays(int days, decimal? discountPercentage = null)
        {
            if (days <= 0)
                throw new ArgumentException("Days must be positive", nameof(days));
                
            var totalPrice = BasePrice * days;
            
            if (discountPercentage.HasValue && discountPercentage.Value > 0)
            {
                var discount = totalPrice * (discountPercentage.Value / 100);
                totalPrice = totalPrice - discount;
            }
            
            return totalPrice;
        }
        
        public bool CanAccommodate(int guestCount)
        {
            return guestCount > 0 && guestCount <= MaxOccupancy;
        }
        
        public int GetAvailableRoomsCount(DateTime checkIn, DateTime checkOut)
        {
            return _rooms.Count(room => room.IsAvailableForPeriod(checkIn, checkOut));
        }
        
        // Green Computing: Efficient data loading
        public void LoadRooms(IEnumerable<Room> rooms)
        {
            _rooms.Clear();
            _rooms.AddRange(rooms);
        }
        
        public override string ToString() => $"{TypeName} (Max: {MaxOccupancy}, Price: {BasePrice})";
    }
}
