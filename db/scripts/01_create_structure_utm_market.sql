-- =================================================================================
-- Script:      01_create_structure_utm_market.sql
-- Author:      Senior Database Architect (Gemini)
-- Date:        2026-02-19
-- Description: Creates the initial table structure for the UTM Market database.
--              This script is idempotent and can be safely re-run.
-- =================================================================================

-- Set script execution options for robustness and performance
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- Ensure the script targets the correct database
USE [develop-utm_mdz0];

-- =================================================================================
-- Table: Producto
-- Description: Stores product information, including inventory and pricing.
-- =================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto]
    (
        -- Core identifier for the product, auto-incrementing integer for performance.
        [ProductoID] INT IDENTITY(1,1) NOT NULL,

        -- Public-facing name of the product. NVARCHAR for full Unicode support.
        [Nombre] NVARCHAR(100) NOT NULL,

        -- Stock Keeping Unit. A unique business key for product tracking.
        -- VARCHAR is suitable as SKU formats are typically non-Unicode.
        [SKU] VARCHAR(20) NOT NULL,

        -- Brand of the product.
        [Marca] NVARCHAR(50) NULL,

        -- Selling price of the product. DECIMAL for high precision financial calculations.
        [Precio] DECIMAL(19,4) NOT NULL,

        -- Current quantity of the product in stock.
        [Stock] INT NOT NULL,

        -- Define the Primary Key constraint
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID] ASC),

        -- Define the UNIQUE constraint for the business key SKU
        CONSTRAINT [UQ_Producto_SKU] UNIQUE NONCLUSTERED ([SKU] ASC),

        -- Integrity Check: Ensure the price is not a negative value.
        CONSTRAINT [CHK_Producto_Precio] CHECK ([Precio] >= 0),

        -- Integrity Check: Ensure the stock level is not a negative value.
        CONSTRAINT [CHK_Producto_Stock] CHECK ([Stock] >= 0)
    );
END
GO

-- =================================================================================
-- Table: Cliente
-- Description: Stores customer information.
-- =================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Cliente]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Cliente]
    (
        -- Core identifier for the customer, auto-incrementing integer.
        [ClienteID] INT IDENTITY(1,1) NOT NULL,

        -- Full name of the customer.
        [FullName] NVARCHAR(100) NOT NULL,

        -- Email of the customer. Must be unique for business logic.
        [Email] NVARCHAR(100) NOT NULL,

        -- Indicates if the customer record is active.
        [IsActive] BIT NOT NULL DEFAULT 1,

        -- Define the Primary Key constraint
        CONSTRAINT [PK_Cliente] PRIMARY KEY CLUSTERED ([ClienteID] ASC),

        -- Define the UNIQUE constraint for Email
        CONSTRAINT [UQ_Cliente_Email] UNIQUE NONCLUSTERED ([Email] ASC)
    );
END
GO

-- =================================================================================
-- Table: Venta
-- Description: Records a single sales transaction header.
-- =================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta]
    (
        -- Primary key for the sale, auto-incrementing.
        [VentaID] INT IDENTITY(1,1) NOT NULL,

        -- Unique folio number for the sale, for invoices or receipts.
        [Folio] VARCHAR(20) NOT NULL,

        -- Timestamp of when the sale occurred.
        [FechaVenta] DATETIME NOT NULL DEFAULT GETDATE(),

        -- Total number of items in the sale.
        [TotalArticulos] INT NOT NULL,

        -- Total monetary value of the sale.
        [TotalVenta] DECIMAL(19,4) NOT NULL,

        -- Status of the sale, controlled by a CHECK constraint.
        -- 1: Pendiente (Pending) - The sale is created but not yet finalized.
        -- 2: Completada (Completed) - The sale has been successfully processed.
        -- 3: Cancelada (Cancelled) - The sale has been voided.
        [Estatus] TINYINT NOT NULL,

        -- Define the Primary Key constraint
        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID] ASC),

        -- Define the UNIQUE constraint for the business key Folio
        CONSTRAINT [UQ_Venta_Folio] UNIQUE NONCLUSTERED ([Folio] ASC),

        -- Integrity Check: Ensure TotalArticulos is a positive value.
        CONSTRAINT [CHK_Venta_TotalArticulos] CHECK ([TotalArticulos] > 0),

        -- Integrity Check: Ensure TotalVenta is not a negative value.
        CONSTRAINT [CHK_Venta_TotalVenta] CHECK ([TotalVenta] >= 0),

        -- Integrity Check: Enforces the allowed states for Estatus.
        CONSTRAINT [CHK_Venta_Estatus] CHECK ([Estatus] IN (1, 2, 3))
    );
END
GO

-- =================================================================================
-- Table: DetalleVenta
-- Description: Stores the line items for each sale, linking products to sales.
-- =================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetalleVenta]
    (
        -- Primary key for the sale detail line.
        [DetalleID] INT IDENTITY(1,1) NOT NULL,

        -- Foreign key linking to the parent Venta record.
        [VentaID] INT NOT NULL,

        -- Foreign key linking to the Product sold.
        [ProductoID] INT NOT NULL,

        -- Price of the product at the time of sale. Stored here to preserve historical price.
        [PrecioUnitario] DECIMAL(19,4) NOT NULL,

        -- Quantity of the product sold in this line item.
        [Cantidad] INT NOT NULL,

        -- Calculated total for this line item (PrecioUnitario * Cantidad).
        [TotalDetalle] DECIMAL(19,4) NOT NULL,

        -- Define the Primary Key constraint
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID] ASC),

        -- Integrity Check: Ensure the quantity is a positive number.
        CONSTRAINT [CHK_DetalleVenta_Cantidad] CHECK ([Cantidad] > 0),

        -- Integrity Check: Ensure the unit price is not a negative value.
        CONSTRAINT [CHK_DetalleVenta_PrecioUnitario] CHECK ([PrecioUnitario] >= 0)
    );

    -- Foreign Key: Links DetalleVenta to the Venta table.
    -- Ensures that every sale detail record belongs to an existing sale.
    -- ON DELETE CASCADE could be an option, but it's safer to handle cancellations at the application layer.
    ALTER TABLE [dbo].[DetalleVenta] WITH CHECK ADD CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY([VentaID])
    REFERENCES [dbo].[Venta] ([VentaID]);

    ALTER TABLE [dbo].[DetalleVenta] CHECK CONSTRAINT [FK_DetalleVenta_Venta];

    -- Foreign Key: Links DetalleVenta to the Producto table.
    -- Ensures that every item sold is a valid product.
    ALTER TABLE [dbo].[DetalleVenta] WITH CHECK ADD CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY([ProductoID])
    REFERENCES [dbo].[Producto] ([ProductoID]);

    ALTER TABLE [dbo].[DetalleVenta] CHECK CONSTRAINT [FK_DetalleVenta_Producto];
END
GO

COMMIT TRANSACTION;

PRINT 'UTM Market database structure created successfully.';
PRINT 'Security and integrity features implemented:';
PRINT '- Primary Keys enforce entity uniqueness for Producto, Venta, and DetalleVenta.';
PRINT '- Foreign Keys establish referential integrity between Venta/DetalleVenta and Producto/DetalleVenta.';
PRINT '- UNIQUE constraints on SKU and Folio prevent duplicate business records.';
PRINT '- CHECK constraints validate data for prices, quantities, stock, and sale status, preventing invalid negative values and ensuring state consistency.';
