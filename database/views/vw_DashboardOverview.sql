CREATE OR ALTER VIEW vw_DashboardOverview AS
SELECT 
    h.Id AS HotelId,
    h.Name AS HotelName,
    COUNT(DISTINCT r.Id) AS TotalRooms,
    COUNT(DISTINCT CASE WHEN r.Status = 'Occupied' THEN r.Id END) AS OccupiedRooms,
    COUNT(DISTINCT CASE WHEN r.Status = 'Available' THEN r.Id END) AS AvailableRooms,
    CAST(COUNT(DISTINCT CASE WHEN r.Status = 'Occupied' THEN r.Id END) AS FLOAT) / 
    NULLIF(COUNT(DISTINCT r.Id), 0) * 100 AS OccupancyRate,
    COUNT(DISTINCT CASE WHEN b.Status = 'CheckedIn' THEN b.Id END) AS ActiveBookings,
    COUNT(DISTINCT CASE WHEN b.CheckInDate = CAST(GETDATE() AS DATE) THEN b.Id END) AS TodayCheckIns,
    COUNT(DISTINCT CASE WHEN b.CheckOutDate = CAST(GETDATE() AS DATE) THEN b.Id END) AS TodayCheckOuts,
    COALESCE(SUM(CASE WHEN rr.RevenueDate = CAST(GETDATE() AS DATE) THEN rr.NetRevenue END), 0) AS TodayRevenue
FROM Hotels h
LEFT JOIN Rooms r ON h.Id = r.HotelId AND r.IsActive = 1
LEFT JOIN Bookings b ON h.Id = b.HotelId AND b.IsActive = 1
LEFT JOIN RevenueRecords rr ON h.Id = rr.HotelId AND rr.IsActive = 1
WHERE h.IsActive = 1
GROUP BY h.Id, h.Name;