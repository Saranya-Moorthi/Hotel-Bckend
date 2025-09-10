CREATE OR ALTER VIEW vw_RevenueTrend AS
SELECT 
    rr.HotelId,
    rr.RevenueDate AS Date,
    rr.RoomRevenue,
    rr.ServiceRevenue,
    rr.NetRevenue AS TotalRevenue
FROM RevenueRecords rr
INNER JOIN Hotels h ON rr.HotelId = h.Id
WHERE h.IsActive = 1 AND rr.IsActive = 1;
