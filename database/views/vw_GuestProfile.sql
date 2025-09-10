CREATE OR ALTER VIEW vw_GuestProfile AS
SELECT 
    g.Id AS GuestId,
    g.FirstName + ' ' + g.LastName AS FullName,
    g.Email,
    g.Phone,
    g.LoyaltyLevel,
    g.TotalStays,
    g.TotalSpentAmount AS TotalSpent,
    g.TotalSpentCurrency AS Currency,
    g.LastStayDate,
    COUNT(b.Id) AS TotalBookings,
    COUNT(CASE WHEN b.Status = 'CheckedOut' THEN 1 END) AS CompletedStays,
    COUNT(CASE WHEN b.Status IN ('Confirmed', 'CheckedIn') THEN 1 END) AS ActiveBookings,
    CASE 
        WHEN g.TotalStays >= 10 THEN 1 
        ELSE 0 
    END AS IsVIP
FROM Guests g
LEFT JOIN Bookings b ON g.Id = b.GuestId AND b.IsActive = 1
WHERE g.IsActive = 1
GROUP BY 
    g.Id, g.FirstName, g.LastName, g.Email, g.Phone, 
    g.LoyaltyLevel, g.TotalStays, g.TotalSpentAmount, 
    g.TotalSpentCurrency, g.LastStayDate;
