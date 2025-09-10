namespace HotelDashboard.Domain.Enums
{
    /// <summary>
    /// Booking status enumeration
    /// </summary>
    public enum BookingStatus
    {
        Pending = 1,
        Confirmed = 2,
        CheckedIn = 3,
        CheckedOut = 4,
        Cancelled = 5,
        NoShow = 6
    }
}