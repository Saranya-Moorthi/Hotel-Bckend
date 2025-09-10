using System;

namespace HotelDashboard.Domain.ValueObjects
{
    /// <summary>
    /// Contact information value object
    /// </summary>
    public record ContactInfo
    {
        public string Email { get; }
        public string Phone { get; }
        public string? Website { get; }
        
        public ContactInfo(string email, string phone, string? website = null)
        {
            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
                throw new ArgumentException("Valid email is required", nameof(email));
            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Phone number is required", nameof(phone));
                
            Email = email.Trim().ToLowerInvariant();
            Phone = phone.Trim();
            Website = website?.Trim();
        }
        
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
    }
}
