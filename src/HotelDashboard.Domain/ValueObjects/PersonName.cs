using System;

namespace HotelDashboard.Domain.ValueObjects
{
    /// <summary>
    /// Person name value object
    /// </summary>
    public record PersonName
    {
        public string FirstName { get; }
        public string LastName { get; }
        public string? MiddleName { get; }
        
        public PersonName(string firstName, string lastName, string? middleName = null)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required", nameof(firstName));
            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required", nameof(lastName));
                
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            MiddleName = middleName?.Trim();
        }
        
        public string FullName => string.IsNullOrWhiteSpace(MiddleName) 
            ? $"{FirstName} {LastName}"
            : $"{FirstName} {MiddleName} {LastName}";
            
        public string DisplayName => $"{LastName}, {FirstName}";
        
        public override string ToString() => FullName;
    }
}