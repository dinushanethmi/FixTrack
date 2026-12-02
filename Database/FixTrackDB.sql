CREATE TABLE dbo.Users
(
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE dbo.Customers
(
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(150) NULL,
    Address NVARCHAR(255) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

    FOREIGN KEY (UserID)
        REFERENCES dbo.Users(UserID)
);

CREATE TABLE dbo.Devices
(
    DeviceID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    DeviceType NVARCHAR(50) NOT NULL,
    Brand NVARCHAR(50) NOT NULL,
    Model NVARCHAR(100) NOT NULL,
    SerialNumber NVARCHAR(100) NULL,
    Notes NVARCHAR(500) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

    FOREIGN KEY (CustomerID)
        REFERENCES dbo.Customers(CustomerID)
);

CREATE TABLE dbo.RepairJobs
(
    RepairID INT IDENTITY(1,1) PRIMARY KEY,
    DeviceID INT NOT NULL,
    IssueDescription NVARCHAR(500) NOT NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Pending',
    RepairCost DECIMAL(12,2) NOT NULL DEFAULT 0,
    ReceivedDate DATETIME NOT NULL DEFAULT GETDATE(),
    CompletedDate DATETIME NULL,

    FOREIGN KEY (DeviceID)
        REFERENCES dbo.Devices(DeviceID),

    CHECK (Status IN
        ('Pending', 'In Progress', 'Completed')),

    CHECK (RepairCost >= 0)
);
