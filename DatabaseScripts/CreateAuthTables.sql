-- Create simple Users table for authentication
CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role NVARCHAR(50) NOT NULL
);

-- Seed example users (passwords should be hashed with SHA256). Run the application to seed users programmatically, or replace hashes below with computed SHA256 values.
-- Example: Admin / Admin123!
-- INSERT INTO dbo.Users (Username, PasswordHash, Role) VALUES ('admin', 'REPLACE_WITH_HASH', 'Admin');
-- INSERT INTO dbo.Users (Username, PasswordHash, Role) VALUES ('shipuser', 'REPLACE_WITH_HASH', 'ShipUser');

-- ShipmentStatusHistories and Shipments assumed to exist already in schema.

GO
