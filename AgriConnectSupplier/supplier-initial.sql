IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Suppliers] (
    [SupplierId] int NOT NULL IDENTITY,
    [SupplierName] nvarchar(100) NOT NULL,
    [Email] nvarchar(450) NOT NULL,
    [PhoneNumber] nvarchar(20) NOT NULL,
    [Region] nvarchar(100) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [RegisteredAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Suppliers] PRIMARY KEY ([SupplierId])
);

CREATE TABLE [SupplierOrders] (
    [SupplierOrderId] int NOT NULL IDENTITY,
    [SupplierId] int NOT NULL,
    [QuotationId] int NOT NULL,
    [DeliveryStatus] nvarchar(max) NOT NULL,
    [OrderDate] datetime2 NOT NULL,
    [DeliveredAt] datetime2 NULL,
    CONSTRAINT [PK_SupplierOrders] PRIMARY KEY ([SupplierOrderId]),
    CONSTRAINT [FK_SupplierOrders_Suppliers_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([SupplierId]) ON DELETE NO ACTION
);

CREATE TABLE [SupplierQuotations] (
    [QuotationId] int NOT NULL IDENTITY,
    [SupplierId] int NOT NULL,
    [SupplyRequestId] int NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [AvailableQuantity] decimal(18,2) NOT NULL,
    [EstimatedDeliveryDate] datetime2 NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_SupplierQuotations] PRIMARY KEY ([QuotationId]),
    CONSTRAINT [FK_SupplierQuotations_Suppliers_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([SupplierId]) ON DELETE NO ACTION
);

CREATE TABLE [SupplyProducts] (
    [SupplyProductId] int NOT NULL IDENTITY,
    [SupplierId] int NOT NULL,
    [ProductName] nvarchar(100) NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [StockQuantity] decimal(18,2) NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [Unit] nvarchar(max) NOT NULL,
    [IsAvailable] bit NOT NULL,
    CONSTRAINT [PK_SupplyProducts] PRIMARY KEY ([SupplyProductId]),
    CONSTRAINT [FK_SupplyProducts_Suppliers_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([SupplierId]) ON DELETE NO ACTION
);

CREATE INDEX [IX_SupplierOrders_SupplierId] ON [SupplierOrders] ([SupplierId]);

CREATE INDEX [IX_SupplierQuotations_SupplierId] ON [SupplierQuotations] ([SupplierId]);

CREATE UNIQUE INDEX [IX_Suppliers_Email] ON [Suppliers] ([Email]);

CREATE INDEX [IX_SupplyProducts_SupplierId] ON [SupplyProducts] ([SupplierId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261120045622_InitialCreate', N'10.0.0');

COMMIT;
GO

