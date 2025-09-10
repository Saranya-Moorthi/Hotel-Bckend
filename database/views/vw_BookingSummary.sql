CREATE OR ALTER VIEW vw_BookingSummary AS
SELECT 
    b.Id AS BookingId,
    b.BookingReference,
    b.HotelId,
    h.Name AS HotelName,
    b.GuestId,
    g.FirstName + ' ' + g.LastName AS GuestName,
    g.Email AS GuestEmail,
    b.CheckInDate,
    b.CheckOutDate,
    DATEDIFF(day, b.CheckInDate, b.CheckOutDate) AS TotalNights,
    b.Adults + b.Children AS TotalGuests,
    b.Status,
    b.PaymentStatus,
    b.TotalAmount,
    b.PaidAmount,
    b.TotalAmount - b.PaidAmount AS OutstandingAmount,
    b.Source,
    COUNT(rb.Id) AS RoomsBooked
FROM Bookings b
INNER JOIN Hotels h ON b.HotelId = h.Id
INNER JOIN Guests g ON b.GuestId = g.Id
LEFT JOIN RoomBookings rb ON b.Id = rb.BookingId AND rb.IsActive = 1
WHERE b.IsActive = 1 AND h.IsActive = 1 AND g.IsActive = 1
GROUP BY 
    b.Id, b.BookingReference, b.HotelId, h.Name, b.GuestId, 
    g.FirstName, g.LastName, g.Email, b.CheckInDate, b.CheckOutDate,
    b.Adults, b.Children, b.Status, b.PaymentStatus, 
    b.TotalAmount, b.PaidAmount, b.Source;
