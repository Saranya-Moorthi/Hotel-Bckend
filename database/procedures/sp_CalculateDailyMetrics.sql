CREATE OR ALTER PROCEDURE sp_CalculateDailyMetrics
    @HotelId INT = NULL,
    @CalculationDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Default to today if no date provided
    IF @CalculationDate IS NULL
        SET @CalculationDate = CAST(GETDATE() AS DATE);
    
    -- Calculate for all hotels if none specified
    DECLARE @HotelIds TABLE (HotelId INT);
    
    IF @HotelId IS NULL
    BEGIN
        INSERT INTO @HotelIds (HotelId)
        SELECT Id FROM Hotels WHERE IsActive = 1;
    END
    ELSE
    BEGIN
        INSERT INTO @HotelIds (HotelId) VALUES (@HotelId);
    END
    
    -- Calculate occupancy metrics
    MERGE OccupancyMetrics AS target
    USING (
        SELECT 
            hi.HotelId,
            @CalculationDate AS MetricDate,
            COUNT(r.Id) AS TotalRooms,
            COUNT(CASE WHEN rb.Id IS NOT NULL THEN 1 END) AS OccupiedRooms,
            COUNT(r.Id) - COUNT(CASE WHEN rb.Id IS NOT NULL THEN 1 END) AS AvailableRooms,
            0 AS OutOfOrderRooms,
            CASE 
                WHEN COUNT(r.Id) > 0 
                THEN CAST(COUNT(CASE WHEN rb.Id IS NOT NULL THEN 1 END) AS DECIMAL(5,2)) / COUNT(r.Id) * 100
                ELSE 0 
            END AS OccupancyRate,
            COALESCE(AVG(rb.RateAmount), 0) AS ADR,
            COALESCE(AVG(rb.RateAmount), 0) * 
            (CASE WHEN COUNT(r.Id) > 0 THEN CAST(COUNT(CASE WHEN rb.Id IS NOT NULL THEN 1 END) AS DECIMAL(5,2)) / COUNT(r.Id) ELSE 0 END) AS RevPAR
        FROM @HotelIds hi
        LEFT JOIN Rooms r ON hi.HotelId = r.HotelId AND r.IsActive = 1
        LEFT JOIN RoomBookings rb ON r.Id = rb.RoomId 
            AND rb.IsActive = 1 
            AND @CalculationDate >= rb.CheckInDate 
            AND @CalculationDate < rb.CheckOutDate
        GROUP BY hi.HotelId
    ) AS source ON target.HotelId = source.HotelId AND target.MetricDate = source.MetricDate
    WHEN MATCHED THEN
        UPDATE SET 
            TotalRooms = source.TotalRooms,
            OccupiedRooms = source.OccupiedRooms,
            AvailableRooms = source.AvailableRooms,
            OccupancyRate = source.OccupancyRate,
            ADR = source.ADR,
            RevPAR = source.RevPAR,
            UpdatedAt = GETUTCDATE()
    WHEN NOT MATCHED THEN
        INSERT (HotelId, MetricDate, TotalRooms, OccupiedRooms, AvailableRooms, OutOfOrderRooms, OccupancyRate, ADR, RevPAR, CreatedAt, IsActive)
        VALUES (source.HotelId, source.MetricDate, source.TotalRooms, source.OccupiedRooms, source.AvailableRooms, source.OutOfOrderRooms, source.OccupancyRate, source.ADR, source.RevPAR, GETUTCDATE(), 1);
    
    -- Calculate revenue records
    MERGE RevenueRecords AS target
    USING (
        SELECT 
            hi.HotelId,
            b.Id AS BookingId,
            @CalculationDate AS RevenueDate,
            COALESCE(SUM(rb.RateAmount), 0) AS RoomRevenue,
            COALESCE(SUM(gs.TotalAmount), 0) AS ServiceRevenue,
            0 AS TaxAmount,
            COALESCE(b.DiscountAmount, 0) AS DiscountAmount,
            'Room' AS RevenueType,
            'Daily calculation' AS Description
        FROM @HotelIds hi
        LEFT JOIN Bookings b ON hi.HotelId = b.HotelId 
            AND b.IsActive = 1 
            AND @CalculationDate >= b.CheckInDate 
            AND @CalculationDate < b.CheckOutDate
        LEFT JOIN RoomBookings rb ON b.Id = rb.BookingId AND rb.IsActive = 1
        LEFT JOIN GuestServices gs ON b.Id = gs.BookingId AND gs.IsActive = 1 AND gs.ServiceDate = @CalculationDate
        WHERE b.Id IS NOT NULL
        GROUP BY hi.HotelId, b.Id, b.DiscountAmount
    ) AS source ON target.HotelId = source.HotelId 
        AND target.RevenueDate = source.RevenueDate 
        AND target.BookingId = source.BookingId
    WHEN MATCHED THEN
        UPDATE SET 
            RoomRevenue = source.RoomRevenue,
            ServiceRevenue = source.ServiceRevenue,
            DiscountAmount = source.DiscountAmount,
            NetRevenue = source.RoomRevenue + source.ServiceRevenue - source.DiscountAmount,
            UpdatedAt = GETUTCDATE()
    WHEN NOT MATCHED THEN
        INSERT (HotelId, BookingId, RevenueDate, RoomRevenue, ServiceRevenue, TaxAmount, DiscountAmount, NetRevenue, RevenueType, Description, CreatedAt, IsActive)
        VALUES (source.HotelId, source.BookingId, source.RevenueDate, source.RoomRevenue, source.ServiceRevenue, source.TaxAmount, source.DiscountAmount, 
                source.RoomRevenue + source.ServiceRevenue - source.DiscountAmount, source.RevenueType, source.Description, GETUTCDATE(), 1);
END;
