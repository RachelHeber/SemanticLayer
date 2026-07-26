-- CreateDatabase.sql
-- Creates a sample source database and the semantic metadata database

-- NOTE: Adjust server permissions and file paths as needed for your environment.

-- Create source sample database
IF DB_ID('SourceSampleDB') IS NULL
BEGIN
	CREATE DATABASE SourceSampleDB;
END
GO

-- Create semantic metadata database
IF DB_ID('SemanticLayerDB') IS NULL
BEGIN
	CREATE DATABASE SemanticLayerDB;
END
GO

-- Create semantic schema and tables in SemanticLayerDB
USE SemanticLayerDB;
GO

CREATE SCHEMA IF NOT EXISTS semantic;
GO

CREATE TABLE IF NOT EXISTS semantic.Connections (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	Name NVARCHAR(200) NOT NULL,
	ConnectionStringReference NVARCHAR(1000) NULL,
	CreatedAt DATETIME2 NOT NULL,
	ModifiedAt DATETIME2 NOT NULL
);

CREATE TABLE IF NOT EXISTS semantic.SemanticTables (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	ConnectionId INT NOT NULL,
	Schema NVARCHAR(128) NOT NULL,
	TableName NVARCHAR(256) NOT NULL,
	BusinessName NVARCHAR(256) NULL,
	Description NVARCHAR(2000) NULL,
	Category NVARCHAR(200) NULL,
	Visible BIT NOT NULL,
	CreatedAt DATETIME2 NOT NULL,
	ModifiedAt DATETIME2 NOT NULL
);

CREATE TABLE IF NOT EXISTS semantic.SemanticColumns (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	SemanticTableId INT NOT NULL,
	ColumnName NVARCHAR(256) NOT NULL,
	BusinessName NVARCHAR(256) NULL,
	Description NVARCHAR(2000) NULL,
	DataTypeHint NVARCHAR(200) NULL,
	Ordinal INT NOT NULL,
	Visible BIT NOT NULL,
	CreatedAt DATETIME2 NOT NULL,
	ModifiedAt DATETIME2 NOT NULL
);

CREATE TABLE IF NOT EXISTS semantic.SemanticProperties (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	EntityType NVARCHAR(200) NOT NULL,
	EntityId INT NOT NULL,
	PropertyName NVARCHAR(200) NOT NULL,
	PropertyValue NVARCHAR(2000) NULL
);

-- Indexes and constraints
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SemanticColumns_SemanticTableId_ColumnName')
BEGIN
	CREATE UNIQUE INDEX IX_SemanticColumns_SemanticTableId_ColumnName ON semantic.SemanticColumns (SemanticTableId, ColumnName);
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SemanticProperties_EntityType_EntityId_PropertyName')
BEGIN
	CREATE INDEX IX_SemanticProperties_EntityType_EntityId_PropertyName ON semantic.SemanticProperties (EntityType, EntityId, PropertyName);
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SemanticTables_ConnectionId_Schema_TableName')
BEGIN
	CREATE UNIQUE INDEX IX_SemanticTables_ConnectionId_Schema_TableName ON semantic.SemanticTables (ConnectionId, Schema, TableName);
END

GO

-- Create a small sample source database schema
USE SourceSampleDB;
GO

CREATE TABLE IF NOT EXISTS dbo.Customers (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	FirstName NVARCHAR(100) NOT NULL,
	LastName NVARCHAR(100) NOT NULL,
	BirthDate DATE NULL,
	Email NVARCHAR(256) NULL
);

CREATE TABLE IF NOT EXISTS dbo.Orders (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	CustomerId INT NOT NULL,
	OrderDate DATETIME2 NOT NULL,
	Amount DECIMAL(18,2) NOT NULL
);

GO
