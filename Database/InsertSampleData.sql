-- InsertSampleData.sql
-- Populates the SourceSampleDB and SemanticLayerDB with realistic sample data

-- Source DB sample rows
USE SourceSampleDB;
GO

INSERT INTO dbo.Customers (FirstName, LastName, BirthDate, Email)
VALUES
(N'Alice', N'Adams', '1985-04-12', 'alice.adams@example.com'),
(N'Bob', N'Bennett', '1990-11-02', 'bob.bennett@example.com'),
(N'Carol', N'Chen', NULL, 'carol.chen@example.com');

INSERT INTO dbo.Orders (CustomerId, OrderDate, Amount)
VALUES
(1, GETUTCDATE(), 120.50),
(1, GETUTCDATE()-1, 75.00),
(2, GETUTCDATE()-2, 320.00);

GO

-- Semantic DB sample rows
USE SemanticLayerDB;
GO

-- Add a Connection record pointing to the SourceSampleDB (update server name if necessary)
INSERT INTO semantic.Connections (Name, ConnectionStringReference, CreatedAt, ModifiedAt)
VALUES (N'Local SourceSampleDB', 'Server=localhost;Database=SourceSampleDB;Trusted_Connection=True;TrustServerCertificate=True;', GETUTCDATE(), GETUTCDATE());

DECLARE @connId INT = SCOPE_IDENTITY();

-- Semantic table for Customers
INSERT INTO semantic.SemanticTables (ConnectionId, Schema, TableName, BusinessName, Description, Category, Visible, CreatedAt, ModifiedAt)
VALUES (@connId, 'dbo', 'Customers', 'Customers (Business)', 'Customer master data for demo', 'Master', 1, GETUTCDATE(), GETUTCDATE());

DECLARE @custTableId INT = SCOPE_IDENTITY();

-- Semantic columns for Customers (note: some business names differ)
INSERT INTO semantic.SemanticColumns (SemanticTableId, ColumnName, BusinessName, Description, DataTypeHint, Ordinal, Visible, CreatedAt, ModifiedAt)
VALUES
(@custTableId, 'Id', 'CustomerId', 'Primary key', 'int', 0, 1, GETUTCDATE(), GETUTCDATE()),
(@custTableId, 'FirstName', 'First Name', 'Customer given name', 'nvarchar(100)', 1, 1, GETUTCDATE(), GETUTCDATE()),
(@custTableId, 'LastName', 'Last Name', 'Customer family name', 'nvarchar(100)', 2, 1, GETUTCDATE(), GETUTCDATE()),
(@custTableId, 'Email', 'Email Address', 'Contact email', 'nvarchar(256)', 4, 1, GETUTCDATE(), GETUTCDATE());

-- Add semantic properties (virtual fields) for the Customers table
INSERT INTO semantic.SemanticProperties (EntityType, EntityId, PropertyName, PropertyValue)
VALUES
('SemanticTable', @custTableId, 'FullName', NULL),
('SemanticTable', @custTableId, 'CustomerAge', NULL),
('SemanticTable', @custTableId, 'DisplayName', NULL);

-- Semantic table for Orders
INSERT INTO semantic.SemanticTables (ConnectionId, Schema, TableName, BusinessName, Description, Category, Visible, CreatedAt, ModifiedAt)
VALUES (@connId, 'dbo', 'Orders', 'Orders', 'Customer orders', 'Transactions', 1, GETUTCDATE(), GETUTCDATE());

DECLARE @ordersTableId INT = SCOPE_IDENTITY();

INSERT INTO semantic.SemanticColumns (SemanticTableId, ColumnName, BusinessName, Description, DataTypeHint, Ordinal, Visible, CreatedAt, ModifiedAt)
VALUES
(@ordersTableId, 'Id', 'OrderId', 'Order primary key', 'int', 0, 1, GETUTCDATE(), GETUTCDATE()),
(@ordersTableId, 'CustomerId', 'CustomerId', 'FK to customer', 'int', 1, 1, GETUTCDATE(), GETUTCDATE()),
(@ordersTableId, 'OrderDate', 'Order Date', 'When order placed', 'datetime2', 2, 1, GETUTCDATE(), GETUTCDATE()),
(@ordersTableId, 'Amount', 'Total Amount', 'Order total amount', 'decimal(18,2)', 3, 1, GETUTCDATE(), GETUTCDATE());

-- Add a property to Orders table
INSERT INTO semantic.SemanticProperties (EntityType, EntityId, PropertyName, PropertyValue)
VALUES ('SemanticTable', @ordersTableId, 'DisplayAmount', NULL);

GO
