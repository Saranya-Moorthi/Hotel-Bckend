using System;
using HotelDashboard.Domain.Enums;
using HotelDashboard.Domain.ValueObjects;

namespace HotelDashboard.Domain.Entities
{
    /// <summary>
    /// Hotel service entity for additional revenue streams
    /// </summary>
    public class Service : BaseEntity
    {
        public int HotelId { get; private set; }
        public string ServiceName { get; private set; }
        public string Description { get; private set; }
        public RevenueType Category { get; private set; }
        public Money Price { get; private set; }
        public bool IsPerPerson { get; private set; }
        public bool IsPerNight { get; private set; }
        public string? ImageUrl { get; private set; }
        public int SortOrder { get; private set; }
        
        // Navigation properties
        public virtual Hotel Hotel { get; private set; } = null!;
        
        // Parameterless constructor for EF Core
        protected Service() : base() { }
        
        public Service(
            int hotelId,
            string serviceName,
            string description,
            RevenueType category,
            Money price,
            bool isPerPerson = false,
            bool isPerNight = false) : base()
        {
            SetHotelId(hotelId);
            SetServiceName(serviceName);
            SetDescription(description);
            SetCategory(category);
            SetPrice(price);
            IsPerPerson = isPerPerson;
            IsPerNight = isPerNight;
            SortOrder = 0;
        }
        
        public void SetHotelId(int hotelId)
        {
            if (hotelId <= 0)
                throw new ArgumentException("Hotel ID must be positive", nameof(hotelId));
                
            HotelId = hotelId;
            MarkAsUpdated();
        }
        
        public void SetServiceName(string serviceName)
        {
            if (string.IsNullOrWhiteSpace(serviceName))
                throw new ArgumentException("Service name cannot be empty", nameof(serviceName));
            if (serviceName.Length > 100)
                throw new ArgumentException("Service name cannot exceed 100 characters", nameof(serviceName));
                
            ServiceName = serviceName.Trim();
            MarkAsUpdated();
        }
        
        public void SetDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty", nameof(description));
                
            Description = description.Trim();
            MarkAsUpdated();
        }
        
        public void SetCategory(RevenueType category)
        {
            Category = category;
            MarkAsUpdated();
        }
        
        public void SetPrice(Money price)
        {
            if (price.Amount < 0)
                throw new ArgumentException("Price cannot be negative", nameof(price));
                
            Price = price;
            MarkAsUpdated();
        }
        
        public void UpdatePerPersonFlag(bool isPerPerson)
        {
            IsPerPerson = isPerPerson;
            MarkAsUpdated();
        }
        
        public void UpdatePerNightFlag(bool isPerNight)
        {
            IsPerNight = isPerNight;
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
        public Money CalculatePrice(int quantity = 1, int persons = 1, int nights = 1)
        {
            if (quantity <= 0) quantity = 1;
            if (persons <= 0) persons = 1;
            if (nights <= 0) nights = 1;
            
            var basePrice = Price * quantity;
            
            if (IsPerPerson)
                basePrice = basePrice * persons;
                
            if (IsPerNight)
                basePrice = basePrice * nights;
                
            return basePrice;
        }
        
        public override string ToString() => $"{ServiceName} - {Category} ({Price})";
    }
}
