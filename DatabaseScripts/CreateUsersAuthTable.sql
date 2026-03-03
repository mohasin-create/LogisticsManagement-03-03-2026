-- Create Users table for authentication
CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(64) NOT NULL, -- hex string of SHA-256
    Role NVARCHAR(50) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

-- Seed example users with SHA-256 hashed passwords (computed on the server)
-- Passwords: Admin -> Admin123!, ShipUser -> Ship123!
INSERT INTO dbo.Users (Username, Password, Role)
VALUES
('admin', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Admin123!'), 2), 'Admin'),
('shipuser', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Ship123!'), 2), 'ShipUser');

GO
