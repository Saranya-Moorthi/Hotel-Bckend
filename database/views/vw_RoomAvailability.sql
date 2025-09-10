CREATE OR ALTER VIEW vw_RoomAvailability AS
SELECT 
    r.Id AS RoomId,
    r.HotelId,
    r.RoomNumber,
    r.Floor,
    r.Status,
    rt.TypeName AS RoomType,
    rt.MaxOccupancy,
    rt.BasePriceAmount AS BasePrice,
    rt.BasePriceCurrency AS PriceCurrency,
    CASE 
        WHEN r.Status = 'Available' AND r.IsActive = 1 THEN 1 
        ELSE 0 
    END AS IsAvailable,
    r.LastCleanedAt,
    r.LastMaintenanceAt
FROM Rooms r
INNER JOIN RoomTypes rt ON r.RoomTypeId = rt.Id
INNER JOIN Hotels h ON r.HotelId = h.Id
WHERE h.IsActive = 1 AND r.IsActive = 1 AND rt.IsActive = 1;