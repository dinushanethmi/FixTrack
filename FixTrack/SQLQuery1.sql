
IF OBJECT_ID('dbo.Devices', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Devices]
    (
        DeviceID INT IDENTITY(1,1) PRIMARY KEY,
        CustomerID INT NOT NULL,
        DeviceType NVARCHAR(50) NOT NULL,
        Brand NVARCHAR(50) NOT NULL,
        Model NVARCHAR(100) NOT NULL,
        SerialNumber NVARCHAR(100) NULL,
        Notes NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CONSTRAINT FK_Devices_Customers
            FOREIGN KEY (CustomerID)
            REFERENCES dbo.Customers(CustomerID)
    );
END;
