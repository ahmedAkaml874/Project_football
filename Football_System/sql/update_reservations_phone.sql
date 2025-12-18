-- 1) Add Phone column (run once)
ALTER TABLE dbo.Reservations
ADD Phone NVARCHAR(11) NULL;
GO

-- 2) Modify AddReservation to accept @Phone and insert it (merge into your existing proc logic)
ALTER PROCEDURE dbo.AddReservation
    @CustomerName NVARCHAR(200),
    @StartTime DATETIME,
    @EndTime DATETIME,
    @FieldName NVARCHAR(200),
    @Phone NVARCHAR(11) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- Keep your existing validations/conflict checks here...

    INSERT INTO dbo.Reservations (CustomerName, StartTime, EndTime, FieldName, Phone)
    VALUES (@CustomerName, @StartTime, @EndTime, @FieldName, @Phone);
END
GO

-- 3) Ensure search procs return Phone (example)
ALTER PROCEDURE dbo.SearchReservationsByDate
    @Date DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ReservationID, CustomerName, StartTime, EndTime, FieldName, Phone
    FROM dbo.Reservations
    WHERE CAST(StartTime AS DATE) = CAST(@Date AS DATE)
    ORDER BY StartTime;
END
GO