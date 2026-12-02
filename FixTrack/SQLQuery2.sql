
IF OBJECT_ID('dbo.RepairJobs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.RepairJobs
    (
        RepairID INT IDENTITY(1,1) PRIMARY KEY,
        DeviceID INT NOT NULL,
        IssueDescription NVARCHAR(500) NOT NULL,
        Status NVARCHAR(30) NOT NULL DEFAULT 'Pending',
        RepairCost DECIMAL(12,2) NOT NULL DEFAULT 0,
        ReceivedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CompletedDate DATETIME NULL,

        CONSTRAINT FK_RepairJobs_Devices
            FOREIGN KEY (DeviceID)
            REFERENCES dbo.Devices(DeviceID),

        CONSTRAINT CK_RepairJobs_Status
            CHECK (Status IN
                ('Pending', 'In Progress', 'Completed')),

        CONSTRAINT CK_RepairJobs_Cost
            CHECK (RepairCost >= 0)
    );
END;
