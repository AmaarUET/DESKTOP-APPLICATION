IF DB_ID('StudentFeeDb') IS NULL
BEGIN
    CREATE DATABASE StudentFeeDb;
END
GO

USE StudentFeeDb;
GO

IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        Id         INT           IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
        Name       NVARCHAR(100) NOT NULL,
        RollNo     NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Students_RollNo UNIQUE,
        TotalFee   INT           NOT NULL,
        PaidFee    INT           NOT NULL,
        PendingFee INT           NOT NULL,
        Username   NVARCHAR(50)  NULL,
        Password   NVARCHAR(100) NULL,
        CONSTRAINT CK_Students_Fees CHECK (
            TotalFee >= 0 AND
            PaidFee >= 0 AND
            PendingFee >= 0 AND
            PaidFee + PendingFee = TotalFee
        )
    );
END
ELSE
BEGIN
    IF COL_LENGTH('dbo.Students', 'Username') IS NULL
        ALTER TABLE dbo.Students ADD Username NVARCHAR(50) NULL;

    IF COL_LENGTH('dbo.Students', 'Password') IS NULL
        ALTER TABLE dbo.Students ADD Password NVARCHAR(100) NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_Students_Username' AND object_id = OBJECT_ID('dbo.Students')
)
BEGIN
    CREATE UNIQUE INDEX UX_Students_Username
    ON dbo.Students(Username)
    WHERE Username IS NOT NULL;
END
GO

-- Default sample students from uistudent.cs (logins left unassigned until Finance Manager sets them)
IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (Name, RollNo, TotalFee, PaidFee, PendingFee, Username, Password)
    VALUES
        ('AMAAR', '2026s-cs-7', 700000, 0, 700000, NULL, NULL),
        ('ARMAN', '2026s-cs-3', 800000, 0, 800000, NULL, NULL),
        ('SAMIE', '2026s-cs-9', 900000, 0, 900000, NULL, NULL),
        ('TALAL', '2026s-cs-4', 400000, 0, 400000, NULL, NULL),
        ('AHMAD', '2026s-cs-6', 500000, 0, 500000, NULL, NULL);
END
GO
