namespace HotelDashboard.Domain.Enums
{
    /// <summary>
    /// Payment status enumeration
    /// </summary>
    public enum PaymentStatus
    {
        Pending = 1,
        Partial = 2,
        Paid = 3,
        Refunded = 4,
        Failed = 5,
        Cancelled = 6
    }
}