using System;

namespace HotelDashboard.Domain.ValueObjects
{
    /// <summary>
    /// Address value object - Immutable and self-validating
    /// </summary>
    public record Address
    {
        public string Street { get; }
        public string City { get; }
        public string State { get; }
        public string Country { get; }
        public string PostalCode { get; }
        
        public Address(string street, string city, string state, string country, string postalCode)
        {
            if (string.IsNullOrWhiteSpace(street))
                throw new ArgumentException("Street cannot be empty", nameof(street));
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City cannot be empty", nameof(city));
            if (string.IsNullOrWhiteSpace(country))
                throw new ArgumentException("Country cannot be empty", nameof(country));
                
            Street = street.Trim();
            City = city.Trim();
            State = state?.Trim() ?? string.Empty;
            Country = country.Trim();
            PostalCode = postalCode?.Trim() ?? string.Empty;
        }
        
        public string GetFullAddress() => $"{Street}, {City}, {State} {PostalCode}, {Country}".Trim();
        
        public override string ToString() => GetFullAddress();
    }
}