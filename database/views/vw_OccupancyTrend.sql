CREATE OR ALTER VIEW vw_OccupancyTrend AS
SELECT 
    om.HotelId,
    om.MetricDate AS Date,
    om.OccupancyRate,
    om.TotalRooms,
    om.OccupiedRooms
FROM OccupancyMetrics om
INNER JOIN Hotels h ON om.HotelId = h.Id
WHERE h.IsActive = 1 AND om.IsActive = 1;

