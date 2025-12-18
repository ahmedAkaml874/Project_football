-- 1) Create and use the database

CREATE DATABASE FootballDB;
GO

USE FootballDB;
GO

-- 2) Stadium Schedule — 20 Fixed Stadiums
CREATE TABLE Fields (
    FieldID INT IDENTITY(1,1) PRIMARY KEY,
    FieldName VARCHAR(100) NOT NULL,
    Location VARCHAR(200) NOT NULL,
    PricePerHour DECIMAL(10,2) NOT NULL CHECK (PricePerHour > 0),
    IsActive BIT NOT NULL DEFAULT 1
);
GO

-- Enter 20 fixed fields
INSERT INTO Fields (FieldName, Location, PricePerHour, IsActive)
VALUES
('Green Field 1', 'University Street', 200.00, 1),
('Green Field 2', 'University Street', 200.00, 1),
('Green Field 3', 'Club Street', 190.00, 1),
('Green Field 4', 'Club Street', 190.00, 1),
('City Stadium 1', 'King Street', 220.00, 1),
('City Stadium 2', 'King Street', 220.00, 1),
('Rowad Arena 1', 'Industrial Zone', 240.00, 1),
('Rowad Arena 2', 'Industrial Zone', 240.00, 1),
('Hilal Pitch 1', 'Kamel El-Shenawy', 210.00, 1),
('Hilal Pitch 2', 'Kamel El-Shenawy', 210.00, 1),
('Peace Ground 1', 'Peace Street', 180.00, 1),
('Peace Ground 2', 'Peace Street', 180.00, 1),
('Victory Field 1', 'Victory Street', 230.00, 1),
('Victory Field 2', 'Victory Street', 230.00, 1),
('Ahram Turf 1', 'Ahram District', 170.00, 1),
('Ahram Turf 2', 'Ahram District', 170.00, 1),
('Youth Arena 1', 'Sports Street', 260.00, 1),
('Youth Arena 2', 'Sports Street', 260.00, 1),
('Football Zone 1', 'Market Street', 195.00, 1),
('Football Zone 2', 'Market Street', 195.00, 1);
GO

-- 3) Customers Table
CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Phone VARCHAR(30),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 4) Reservations Table
CREATE TABLE Reservations (
    ReservationID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NULL,
    CustomerName NVARCHAR(150) NOT NULL,
    FieldID INT NOT NULL,
    StartTime DATETIME NOT NULL,
    EndTime DATETIME NOT NULL,
    TotalPrice DECIMAL(10,2) NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Confirmed',
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Reservations_Fields FOREIGN KEY (FieldID) REFERENCES Fields(FieldID),
    CONSTRAINT FK_Reservations_Customers FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    CONSTRAINT CK_Reservations_Times CHECK (StartTime < EndTime)
);
GO
-- 5) View Detailed Bookings
CREATE VIEW ViewReservations AS
SELECT
    R.ReservationID,
    ISNULL(R.CustomerName, C.FullName) AS CustomerName,
    C.Phone,
    F.FieldID,
    F.FieldName,
    F.Location,
    R.StartTime,
    R.EndTime,
    R.TotalPrice,
    R.Status,
    R.CreatedAt
FROM Reservations R
LEFT JOIN Customers C ON R.CustomerID = C.CustomerID
JOIN Fields F ON R.FieldID = F.FieldID;
GO

-- 6) Stored Procedure: Add Reservation

CREATE PROCEDURE AddReservation
    @CustomerName NVARCHAR(150),
    @CustomerID INT = NULL,
    @FieldName VARCHAR(100) = NULL,
    @Location VARCHAR(200) = NULL,
    @StartTime DATETIME,
    @EndTime DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    -- Check the name
 
    IF (@CustomerName IS NULL OR LTRIM(RTRIM(@CustomerName)) = '')
    BEGIN
        RAISERROR('Customer name is required.', 16, 1);
        RETURN;
    END
    -- Time check
 
    IF (@StartTime >= @EndTime)
    BEGIN
        RAISERROR('StartTime must be earlier than EndTime.', 16, 1);
        RETURN;
    END

   -- 30 days
    IF NOT (
        CAST(@StartTime AS DATE) >= CAST(GETDATE() AS DATE)
        AND CAST(@StartTime AS DATE) <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE))
    )
    BEGIN
        RAISERROR('Reservations allowed only within 30 days.', 16, 1);
        RETURN;
    END

    -- Choosing the appropriate field
    DECLARE @ChosenFieldID INT;

    -- By name
    IF (@FieldName IS NOT NULL AND LTRIM(RTRIM(@FieldName)) <> '')
    BEGIN
        SELECT TOP 1 @ChosenFieldID = FieldID
        FROM Fields
        WHERE FieldName = @FieldName
        AND IsActive = 1
        AND FieldID NOT IN (
            SELECT FieldID FROM Reservations
            WHERE (StartTime < @EndTime AND EndTime > @StartTime)
        );
    END
    -- in place
   
    IF (@ChosenFieldID IS NULL AND @Location IS NOT NULL AND LTRIM(RTRIM(@Location)) <> '')
    BEGIN
        SELECT TOP 1 @ChosenFieldID = FieldID
        FROM Fields
        WHERE Location = @Location
        AND IsActive = 1
        AND FieldID NOT IN (
            SELECT FieldID FROM Reservations
            WHERE (StartTime < @EndTime AND EndTime > @StartTime)
        )
        ORDER BY FieldID;
    END

    IF (@ChosenFieldID IS NULL)
    BEGIN
        RAISERROR('No available field for selected criteria.', 16, 1);
        RETURN;
    END

 -- Price Calculation
    DECLARE @PricePerHour DECIMAL(10,2);
    SELECT @PricePerHour = PricePerHour FROM Fields WHERE FieldID = @ChosenFieldID;

    DECLARE @Minutes INT = DATEDIFF(MINUTE, @StartTime, @EndTime);
    DECLARE @Total DECIMAL(10,2) = ROUND((@Minutes / 60.0) * @PricePerHour, 2);

 
    DECLARE @FinalCustomerID INT = @CustomerID;
    IF (@FinalCustomerID IS NULL)
    BEGIN
        INSERT INTO Customers (FullName)
        VALUES (@CustomerName);
        SET @FinalCustomerID = SCOPE_IDENTITY();
    END

  -- Reservation
    INSERT INTO Reservations (CustomerID, CustomerName, FieldID, StartTime, EndTime, TotalPrice)
    VALUES (@FinalCustomerID, @CustomerName, @ChosenFieldID, @StartTime, @EndTime, @Total);

    SELECT SCOPE_IDENTITY() AS ReservationID,
           @ChosenFieldID AS FieldID,
           @Total AS TotalPrice,
           'Reservation created successfully.' AS Message;

END;
GO

-- 7) Procedure: Modify Reservation

CREATE PROCEDURE UpdateReservation
    @ReservationID INT,
    @StartTime DATETIME,
    @EndTime DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Reservations WHERE ReservationID = @ReservationID)
    BEGIN
        RAISERROR('Reservation not found.', 16, 1);
        RETURN;
    END

    DECLARE @FieldID INT;
    SELECT @FieldID = FieldID FROM Reservations WHERE ReservationID = @ReservationID;

 
    IF EXISTS (
        SELECT 1 FROM Reservations
        WHERE FieldID = @FieldID
        AND ReservationID <> @ReservationID
        AND (StartTime < @EndTime AND EndTime > @StartTime)
    )
    BEGIN
        RAISERROR('This time is already booked.', 16, 1);
        RETURN;
    END

    UPDATE Reservations
    SET StartTime = @StartTime,
        EndTime = @EndTime
    WHERE ReservationID = @ReservationID;

    PRINT 'Reservation updated successfully.';
END;
GO

-- 8) Procedure: Canceling the reservation

CREATE PROCEDURE CancelReservation
    @ReservationID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Reservations WHERE ReservationID = @ReservationID)
    BEGIN
        RAISERROR('Reservation not found.', 16, 1);
        RETURN;
    END

    UPDATE Reservations
    SET Status = 'Canceled'
    WHERE ReservationID = @ReservationID;

    PRINT 'Reservation canceled successfully.';
END;
GO


-- 9) Procedure: Search by date
CREATE PROCEDURE SearchReservationsByDate
    @Date DATE
AS
BEGIN
    SELECT * FROM ViewReservations
    WHERE CAST(StartTime AS DATE) = @Date
    ORDER BY StartTime;
END;
GO

-- 10) Procedure: Search by stadium
CREATE PROCEDURE SearchReservationsByField
    @FieldName VARCHAR(100)
AS
BEGIN
    SELECT * FROM ViewReservations
    WHERE FieldName = @FieldName
    ORDER BY StartTime;
END;
GO

-- 11) Procedure: Search by Client
CREATE PROCEDURE SearchReservationsByCustomer
    @CustomerName NVARCHAR(150)
AS
BEGIN
    SELECT * FROM ViewReservations
    WHERE CustomerName LIKE '%' + @CustomerName + '%'
    ORDER BY StartTime;
END;
GO

-- 12) Booking Display Test

SELECT * FROM ViewReservations ORDER BY StartTime;
GO

PRINT ' All SQL Script Executed Successfully!';
GO
