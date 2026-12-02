/*
    WangJengPOS initial schema
    SQL Server 2019+

    Creates WangJengPOSDB if it does not exist, then creates the schema in that database.
    If the database already contains this schema, the script stops without changing it.

    Posted business documents are append-only by application policy. Foreign keys use
    SQL Server's default NO ACTION behavior; no cascading deletes, triggers, or procedures
    are used. Cross-row totals, posting transitions, return limits, partial receiving,
    and atomic inventory/cash updates must be enforced by Infrastructure in Phase 2.

    Inventory source references use nullable FKs to each supported detail table rather
    than SourceDocumentType/SourceDocumentId. Exactly one source detail is required.
    Reversal transactions retain the same source-detail FK and point to the original
    movement through ReversesStockTransactionId.
*/
IF DB_ID(N'WangJengPOSDB') IS NULL
BEGIN
    CREATE DATABASE [WangJengPOSDB];
END;
GO

USE [WangJengPOSDB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL
       OR OBJECT_ID(N'dbo.Sales', N'U') IS NOT NULL
       OR OBJECT_ID(N'dbo.StockTransactions', N'U') IS NOT NULL
    BEGIN
        ;THROW 51000, 'WangJengPOS schema already exists in this database. Use an empty validation/database target.', 1;
    END;

    /*
        Document numbers are allocated with NEXT VALUE FOR in the application.
        Sequences are concurrency-safe; gaps are expected and must not be reused.
        The unique document-number constraints remain the final duplicate guard.
    */
    CREATE SEQUENCE dbo.SeqSaleDocument AS BIGINT START WITH 1 INCREMENT BY 1 CACHE 50;
    CREATE SEQUENCE dbo.SeqSaleReturnDocument AS BIGINT START WITH 1 INCREMENT BY 1 CACHE 50;
    CREATE SEQUENCE dbo.SeqSaleCancellationDocument AS BIGINT START WITH 1 INCREMENT BY 1 CACHE 50;
    CREATE SEQUENCE dbo.SeqPurchaseOrderDocument AS BIGINT START WITH 1 INCREMENT BY 1 CACHE 50;
    CREATE SEQUENCE dbo.SeqGoodsReceiptDocument AS BIGINT START WITH 1 INCREMENT BY 1 CACHE 50;
    CREATE SEQUENCE dbo.SeqStockAdjustmentDocument AS BIGINT START WITH 1 INCREMENT BY 1 CACHE 50;
    CREATE SEQUENCE dbo.SeqStockCountDocument AS BIGINT START WITH 1 INCREMENT BY 1 CACHE 50;
    CREATE SEQUENCE dbo.SeqStockTransferDocument AS BIGINT START WITH 1 INCREMENT BY 1 CACHE 50;
    CREATE SEQUENCE dbo.SeqCashShiftDocument AS BIGINT START WITH 1 INCREMENT BY 1 CACHE 50;
    CREATE SEQUENCE dbo.SeqCashTransactionDocument AS BIGINT START WITH 1 INCREMENT BY 1 CACHE 50;
    CREATE SEQUENCE dbo.SeqCashClosingDocument AS BIGINT START WITH 1 INCREMENT BY 1 CACHE 50;

    /* User and authorization masters. PasswordHash is populated only by the application. */
    CREATE TABLE dbo.Employees
    (
        EmployeeId            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Employees PRIMARY KEY,
        EmployeeCode          NVARCHAR(30) NOT NULL,
        FirstName             NVARCHAR(100) NOT NULL,
        LastName              NVARCHAR(100) NOT NULL,
        Phone                 NVARCHAR(30) NULL,
        Email                 NVARCHAR(254) NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Employees_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_Employees_EmployeeCode UNIQUE (EmployeeCode)
    );

    CREATE TABLE dbo.Users
    (
        UserId                INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        EmployeeId            INT NOT NULL,
        UserName              NVARCHAR(100) NOT NULL,
        PasswordHash          NVARCHAR(512) NOT NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
        MustChangePassword    BIT NOT NULL CONSTRAINT DF_Users_MustChangePassword DEFAULT (0),
        FailedLoginCount      INT NOT NULL CONSTRAINT DF_Users_FailedLoginCount DEFAULT (0),
        LockoutUntil          DATETIME2(3) NULL,
        LastLoginAt           DATETIME2(3) NULL,
        PasswordChangedAt     DATETIME2(3) NULL,
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_Users_EmployeeId UNIQUE (EmployeeId),
        CONSTRAINT UQ_Users_UserName UNIQUE (UserName),
        CONSTRAINT CK_Users_FailedLoginCount CHECK (FailedLoginCount >= 0),
        CONSTRAINT FK_Users_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees(EmployeeId),
        CONSTRAINT FK_Users_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Users_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    ALTER TABLE dbo.Employees
        ADD CONSTRAINT FK_Employees_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId);
    ALTER TABLE dbo.Employees
        ADD CONSTRAINT FK_Employees_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId);

    CREATE TABLE dbo.Roles
    (
        RoleId                INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
        RoleCode              NVARCHAR(50) NOT NULL,
        RoleName              NVARCHAR(100) NOT NULL,
        Description           NVARCHAR(500) NULL,
        IsSystemRole          BIT NOT NULL CONSTRAINT DF_Roles_IsSystemRole DEFAULT (0),
        IsActive              BIT NOT NULL CONSTRAINT DF_Roles_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Roles_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_Roles_RoleCode UNIQUE (RoleCode),
        CONSTRAINT FK_Roles_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Roles_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.Permissions
    (
        PermissionId          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Permissions PRIMARY KEY,
        PermissionCode        NVARCHAR(100) NOT NULL,
        PermissionName        NVARCHAR(150) NOT NULL,
        PermissionGroup       NVARCHAR(80) NOT NULL,
        Description           NVARCHAR(500) NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_Permissions_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Permissions_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_Permissions_PermissionCode UNIQUE (PermissionCode),
        CONSTRAINT FK_Permissions_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Permissions_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.UserRoles
    (
        UserId                INT NOT NULL,
        RoleId                INT NOT NULL,
        AssignedAt            DATETIME2(3) NOT NULL CONSTRAINT DF_UserRoles_AssignedAt DEFAULT (SYSUTCDATETIME()),
        AssignedByUserId      INT NULL,
        CONSTRAINT PK_UserRoles PRIMARY KEY (UserId, RoleId),
        CONSTRAINT FK_UserRoles_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_UserRoles_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId),
        CONSTRAINT FK_UserRoles_AssignedBy FOREIGN KEY (AssignedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.RolePermissions
    (
        RoleId                INT NOT NULL,
        PermissionId          INT NOT NULL,
        GrantedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_RolePermissions_GrantedAt DEFAULT (SYSUTCDATETIME()),
        GrantedByUserId       INT NULL,
        CONSTRAINT PK_RolePermissions PRIMARY KEY (RoleId, PermissionId),
        CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId),
        CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES dbo.Permissions(PermissionId),
        CONSTRAINT FK_RolePermissions_GrantedBy FOREIGN KEY (GrantedByUserId) REFERENCES dbo.Users(UserId)
    );

    /* Product and pricing masters. ProductUnitConversions stores each unit's factor to the stock unit. */
    CREATE TABLE dbo.Categories
    (
        CategoryId            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
        ParentCategoryId      INT NULL,
        CategoryCode          NVARCHAR(30) NOT NULL,
        CategoryName          NVARCHAR(120) NOT NULL,
        Description           NVARCHAR(500) NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_Categories_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Categories_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_Categories_CategoryCode UNIQUE (CategoryCode),
        CONSTRAINT CK_Categories_NotOwnParent CHECK (ParentCategoryId IS NULL OR ParentCategoryId <> CategoryId),
        CONSTRAINT FK_Categories_Parent FOREIGN KEY (ParentCategoryId) REFERENCES dbo.Categories(CategoryId),
        CONSTRAINT FK_Categories_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Categories_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.Units
    (
        UnitId                INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Units PRIMARY KEY,
        UnitCode              NVARCHAR(20) NOT NULL,
        UnitName              NVARCHAR(80) NOT NULL,
        UnitNameEnglish       NVARCHAR(80) NULL,
        DimensionCode         NVARCHAR(20) NOT NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_Units_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Units_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_Units_UnitCode UNIQUE (UnitCode),
        CONSTRAINT CK_Units_Dimension CHECK (DimensionCode IN (N'Count', N'Mass', N'Length', N'Volume', N'Area', N'Other')),
        CONSTRAINT FK_Units_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Units_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.TaxRates
    (
        TaxRateId             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TaxRates PRIMARY KEY,
        TaxCode               NVARCHAR(30) NOT NULL,
        TaxName               NVARCHAR(100) NOT NULL,
        RatePercent           DECIMAL(9,4) NOT NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_TaxRates_IsActive DEFAULT (1),
        EffectiveFrom         DATETIME2(0) NULL,
        EffectiveTo           DATETIME2(0) NULL,
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_TaxRates_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_TaxRates_TaxCode UNIQUE (TaxCode),
        CONSTRAINT CK_TaxRates_Rate CHECK (RatePercent >= 0 AND RatePercent <= 100),
        CONSTRAINT CK_TaxRates_EffectiveDates CHECK (EffectiveTo IS NULL OR EffectiveFrom IS NULL OR EffectiveTo > EffectiveFrom),
        CONSTRAINT FK_TaxRates_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_TaxRates_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.Warehouses
    (
        WarehouseId           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Warehouses PRIMARY KEY,
        WarehouseCode         NVARCHAR(30) NOT NULL,
        WarehouseName         NVARCHAR(120) NOT NULL,
        Address               NVARCHAR(500) NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_Warehouses_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Warehouses_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_Warehouses_WarehouseCode UNIQUE (WarehouseCode),
        CONSTRAINT FK_Warehouses_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Warehouses_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.Suppliers
    (
        SupplierId            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Suppliers PRIMARY KEY,
        SupplierCode          NVARCHAR(30) NOT NULL,
        SupplierName          NVARCHAR(200) NOT NULL,
        TaxIdentifier         NVARCHAR(30) NULL,
        ContactName           NVARCHAR(150) NULL,
        Phone                 NVARCHAR(30) NULL,
        Email                 NVARCHAR(254) NULL,
        Address               NVARCHAR(500) NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_Suppliers_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Suppliers_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_Suppliers_SupplierCode UNIQUE (SupplierCode),
        CONSTRAINT FK_Suppliers_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Suppliers_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.CustomerGroups
    (
        CustomerGroupId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CustomerGroups PRIMARY KEY,
        GroupCode             NVARCHAR(30) NOT NULL,
        GroupName             NVARCHAR(100) NOT NULL,
        Description           NVARCHAR(500) NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_CustomerGroups_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_CustomerGroups_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_CustomerGroups_GroupCode UNIQUE (GroupCode),
        CONSTRAINT FK_CustomerGroups_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_CustomerGroups_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.Customers
    (
        CustomerId            BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
        CustomerCode          NVARCHAR(30) NOT NULL,
        CustomerGroupId       INT NULL,
        DisplayName           NVARCHAR(200) NOT NULL,
        Phone                 NVARCHAR(30) NULL,
        Email                 NVARCHAR(254) NULL,
        TaxIdentifier         NVARCHAR(30) NULL,
        Address               NVARCHAR(500) NULL,
        MemberSince           DATETIME2(0) NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_Customers_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Customers_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_Customers_CustomerCode UNIQUE (CustomerCode),
        CONSTRAINT FK_Customers_CustomerGroups FOREIGN KEY (CustomerGroupId) REFERENCES dbo.CustomerGroups(CustomerGroupId),
        CONSTRAINT FK_Customers_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Customers_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.Products
    (
        ProductId             BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        SKU                   NVARCHAR(50) NOT NULL,
        ProductName           NVARCHAR(200) NOT NULL,
        Description           NVARCHAR(1000) NULL,
        CategoryId            INT NULL,
        StockUnitId           INT NOT NULL,
        PurchaseUnitId        INT NOT NULL,
        SalesUnitId           INT NOT NULL,
        DefaultTaxRateId      INT NULL,
        IsTaxInclusiveDefault BIT NOT NULL CONSTRAINT DF_Products_TaxInclusive DEFAULT (1),
        ReorderLevelBase      DECIMAL(19,4) NOT NULL CONSTRAINT DF_Products_ReorderLevel DEFAULT (0),
        IsActive              BIT NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_Products_SKU UNIQUE (SKU),
        CONSTRAINT CK_Products_ReorderLevel CHECK (ReorderLevelBase >= 0),
        CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId),
        CONSTRAINT FK_Products_StockUnit FOREIGN KEY (StockUnitId) REFERENCES dbo.Units(UnitId),
        CONSTRAINT FK_Products_PurchaseUnit FOREIGN KEY (PurchaseUnitId) REFERENCES dbo.Units(UnitId),
        CONSTRAINT FK_Products_SalesUnit FOREIGN KEY (SalesUnitId) REFERENCES dbo.Units(UnitId),
        CONSTRAINT FK_Products_TaxRates FOREIGN KEY (DefaultTaxRateId) REFERENCES dbo.TaxRates(TaxRateId),
        CONSTRAINT FK_Products_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Products_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.ProductBarcodes
    (
        ProductBarcodeId      BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductBarcodes PRIMARY KEY,
        ProductId             BIGINT NOT NULL,
        UnitId                INT NOT NULL,
        BarcodeValue          NVARCHAR(64) NOT NULL,
        BarcodeType           NVARCHAR(20) NOT NULL CONSTRAINT DF_ProductBarcodes_Type DEFAULT (N'Code128'),
        IsPrimary             BIT NOT NULL CONSTRAINT DF_ProductBarcodes_IsPrimary DEFAULT (0),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_ProductBarcodes_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        CONSTRAINT UQ_ProductBarcodes_Value UNIQUE (BarcodeValue),
        CONSTRAINT FK_ProductBarcodes_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
        CONSTRAINT FK_ProductBarcodes_Units FOREIGN KEY (UnitId) REFERENCES dbo.Units(UnitId),
        CONSTRAINT FK_ProductBarcodes_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.ProductUnitConversions
    (
        ProductUnitConversionId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductUnitConversions PRIMARY KEY,
        ProductId             BIGINT NOT NULL,
        UnitId                INT NOT NULL,
        ConversionToBase      DECIMAL(19,6) NOT NULL,
        IsDefaultPurchaseUnit BIT NOT NULL CONSTRAINT DF_ProductUnitConversions_DefaultPurchase DEFAULT (0),
        IsDefaultSalesUnit    BIT NOT NULL CONSTRAINT DF_ProductUnitConversions_DefaultSales DEFAULT (0),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_ProductUnitConversions_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        CONSTRAINT UQ_ProductUnitConversions_ProductUnit UNIQUE (ProductId, UnitId),
        CONSTRAINT CK_ProductUnitConversions_Factor CHECK (ConversionToBase > 0),
        CONSTRAINT FK_ProductUnitConversions_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
        CONSTRAINT FK_ProductUnitConversions_Units FOREIGN KEY (UnitId) REFERENCES dbo.Units(UnitId),
        CONSTRAINT FK_ProductUnitConversions_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.ProductPrices
    (
        ProductPriceId        BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductPrices PRIMARY KEY,
        ProductId             BIGINT NOT NULL,
        UnitId                INT NOT NULL,
        UnitPrice             DECIMAL(19,4) NOT NULL,
        CurrencyCode          CHAR(3) NOT NULL CONSTRAINT DF_ProductPrices_Currency DEFAULT ('THB'),
        IsTaxInclusive        BIT NOT NULL,
        EffectiveFrom         DATETIME2(0) NOT NULL,
        EffectiveTo           DATETIME2(0) NULL,
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_ProductPrices_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        CONSTRAINT UQ_ProductPrices_ProductUnitStart UNIQUE (ProductId, UnitId, EffectiveFrom),
        CONSTRAINT CK_ProductPrices_Amount CHECK (UnitPrice >= 0),
        CONSTRAINT CK_ProductPrices_EffectiveDates CHECK (EffectiveTo IS NULL OR EffectiveTo > EffectiveFrom),
        CONSTRAINT FK_ProductPrices_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
        CONSTRAINT FK_ProductPrices_Units FOREIGN KEY (UnitId) REFERENCES dbo.Units(UnitId),
        CONSTRAINT FK_ProductPrices_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
    );

    /* Cash configuration and shifts. Only one open shift is permitted per register. */
    CREATE TABLE dbo.PaymentMethods
    (
        PaymentMethodId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PaymentMethods PRIMARY KEY,
        PaymentMethodCode     NVARCHAR(30) NOT NULL,
        PaymentMethodName     NVARCHAR(100) NOT NULL,
        RequiresReference     BIT NOT NULL CONSTRAINT DF_PaymentMethods_RequiresReference DEFAULT (0),
        IsCash                BIT NOT NULL CONSTRAINT DF_PaymentMethods_IsCash DEFAULT (0),
        IsActive              BIT NOT NULL CONSTRAINT DF_PaymentMethods_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_PaymentMethods_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        CONSTRAINT UQ_PaymentMethods_Code UNIQUE (PaymentMethodCode),
        CONSTRAINT FK_PaymentMethods_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.CashRegisters
    (
        CashRegisterId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CashRegisters PRIMARY KEY,
        RegisterCode          NVARCHAR(30) NOT NULL,
        RegisterName          NVARCHAR(100) NOT NULL,
        LocationDescription   NVARCHAR(200) NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_CashRegisters_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_CashRegisters_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        CONSTRAINT UQ_CashRegisters_Code UNIQUE (RegisterCode),
        CONSTRAINT FK_CashRegisters_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.CashShifts
    (
        CashShiftId           BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CashShifts PRIMARY KEY,
        ShiftNumber           NVARCHAR(40) NOT NULL,
        CashRegisterId        INT NOT NULL,
        ShiftStatus           NVARCHAR(20) NOT NULL CONSTRAINT DF_CashShifts_Status DEFAULT (N'Open'),
        OpenedAt              DATETIME2(3) NOT NULL CONSTRAINT DF_CashShifts_OpenedAt DEFAULT (SYSUTCDATETIME()),
        OpenedByUserId        INT NOT NULL,
        OpeningCashAmount     DECIMAL(19,2) NOT NULL CONSTRAINT DF_CashShifts_OpeningCash DEFAULT (0),
        ClosedAt              DATETIME2(3) NULL,
        ClosedByUserId        INT NULL,
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_CashShifts_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_CashShifts_ShiftNumber UNIQUE (ShiftNumber),
        CONSTRAINT CK_CashShifts_Status CHECK
            ((ShiftStatus = N'Open' AND ClosedAt IS NULL AND ClosedByUserId IS NULL)
             OR (ShiftStatus = N'Closed' AND ClosedAt IS NOT NULL AND ClosedByUserId IS NOT NULL)),
        CONSTRAINT CK_CashShifts_OpeningAmount CHECK (OpeningCashAmount >= 0),
        CONSTRAINT FK_CashShifts_CashRegisters FOREIGN KEY (CashRegisterId) REFERENCES dbo.CashRegisters(CashRegisterId),
        CONSTRAINT FK_CashShifts_OpenedBy FOREIGN KEY (OpenedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_CashShifts_ClosedBy FOREIGN KEY (ClosedByUserId) REFERENCES dbo.Users(UserId)
    );
    CREATE UNIQUE INDEX UX_CashShifts_OneOpenPerRegister
        ON dbo.CashShifts(CashRegisterId) WHERE ShiftStatus = N'Open';

    /* Promotions are configuration only; applied discounts are snapshotted on SaleDetails. */
    CREATE TABLE dbo.Promotions
    (
        PromotionId           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Promotions PRIMARY KEY,
        PromotionCode         NVARCHAR(40) NOT NULL,
        PromotionName         NVARCHAR(150) NOT NULL,
        Description           NVARCHAR(500) NULL,
        DiscountType          NVARCHAR(20) NOT NULL,
        DiscountValue         DECIMAL(19,4) NOT NULL,
        MinimumSubtotal       DECIMAL(19,2) NOT NULL CONSTRAINT DF_Promotions_MinSubtotal DEFAULT (0),
        MaximumDiscount       DECIMAL(19,2) NULL,
        StartsAt              DATETIME2(0) NOT NULL,
        EndsAt                DATETIME2(0) NOT NULL,
        IsActive              BIT NOT NULL CONSTRAINT DF_Promotions_IsActive DEFAULT (1),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Promotions_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CONSTRAINT UQ_Promotions_Code UNIQUE (PromotionCode),
        CONSTRAINT CK_Promotions_Type CHECK (DiscountType IN (N'Percent', N'FixedAmount')),
        CONSTRAINT CK_Promotions_Value CHECK
            (DiscountValue > 0 AND (DiscountType <> N'Percent' OR DiscountValue <= 100)),
        CONSTRAINT CK_Promotions_Amounts CHECK
            (MinimumSubtotal >= 0 AND (MaximumDiscount IS NULL OR MaximumDiscount >= 0)),
        CONSTRAINT CK_Promotions_Dates CHECK (EndsAt > StartsAt),
        CONSTRAINT FK_Promotions_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Promotions_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.PromotionProducts
    (
        PromotionId           INT NOT NULL,
        ProductId             BIGINT NOT NULL,
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_PromotionProducts_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_PromotionProducts PRIMARY KEY (PromotionId, ProductId),
        CONSTRAINT FK_PromotionProducts_Promotions FOREIGN KEY (PromotionId) REFERENCES dbo.Promotions(PromotionId),
        CONSTRAINT FK_PromotionProducts_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId)
    );

    CREATE TABLE dbo.PromotionCategories
    (
        PromotionId           INT NOT NULL,
        CategoryId            INT NOT NULL,
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_PromotionCategories_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_PromotionCategories PRIMARY KEY (PromotionId, CategoryId),
        CONSTRAINT FK_PromotionCategories_Promotions FOREIGN KEY (PromotionId) REFERENCES dbo.Promotions(PromotionId),
        CONSTRAINT FK_PromotionCategories_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId)
    );

    /* Sales and immutable pricing/tax/cost snapshots. */
    CREATE TABLE dbo.Sales
    (
        SaleId                BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Sales PRIMARY KEY,
        SaleNumber            NVARCHAR(40) NOT NULL,
        SaleStatus            NVARCHAR(20) NOT NULL CONSTRAINT DF_Sales_Status DEFAULT (N'Draft'),
        SoldAt                DATETIME2(3) NOT NULL CONSTRAINT DF_Sales_SoldAt DEFAULT (SYSUTCDATETIME()),
        CompletedAt           DATETIME2(3) NULL,
        CashShiftId           BIGINT NULL,
        CustomerId            BIGINT NULL,
        EmployeeId            INT NOT NULL,
        CurrencyCode          CHAR(3) NOT NULL CONSTRAINT DF_Sales_Currency DEFAULT ('THB'),
        SubtotalAmount        DECIMAL(19,2) NOT NULL CONSTRAINT DF_Sales_Subtotal DEFAULT (0),
        DiscountAmount        DECIMAL(19,2) NOT NULL CONSTRAINT DF_Sales_Discount DEFAULT (0),
        TaxAmount             DECIMAL(19,2) NOT NULL CONSTRAINT DF_Sales_Tax DEFAULT (0),
        TotalAmount           DECIMAL(19,2) NOT NULL CONSTRAINT DF_Sales_Total DEFAULT (0),
        AmountPaid            DECIMAL(19,2) NOT NULL CONSTRAINT DF_Sales_Paid DEFAULT (0),
        ChangeAmount          DECIMAL(19,2) NOT NULL CONSTRAINT DF_Sales_Change DEFAULT (0),
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_Sales_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NOT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        CompletedByUserId     INT NULL,
        CONSTRAINT UQ_Sales_SaleNumber UNIQUE (SaleNumber),
        CONSTRAINT CK_Sales_Status CHECK (SaleStatus IN (N'Draft', N'Completed', N'Cancelled')),
        CONSTRAINT CK_Sales_Amounts CHECK
            (SubtotalAmount >= 0 AND DiscountAmount >= 0 AND DiscountAmount <= SubtotalAmount
             AND TaxAmount >= 0 AND TotalAmount >= 0 AND AmountPaid >= 0 AND ChangeAmount >= 0),
        CONSTRAINT CK_Sales_Completion CHECK
            ((SaleStatus = N'Draft' AND CompletedAt IS NULL)
             OR (SaleStatus IN (N'Completed', N'Cancelled') AND CompletedAt IS NOT NULL)),
        CONSTRAINT FK_Sales_CashShifts FOREIGN KEY (CashShiftId) REFERENCES dbo.CashShifts(CashShiftId),
        CONSTRAINT FK_Sales_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId),
        CONSTRAINT FK_Sales_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees(EmployeeId),
        CONSTRAINT FK_Sales_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Sales_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_Sales_CompletedBy FOREIGN KEY (CompletedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.SaleDetails
    (
        SaleDetailId          BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SaleDetails PRIMARY KEY,
        SaleId                BIGINT NOT NULL,
        LineNumber            SMALLINT NOT NULL,
        ProductId             BIGINT NOT NULL,
        ProductSKU            NVARCHAR(50) NOT NULL,
        ProductName           NVARCHAR(200) NOT NULL,
        UnitId                INT NOT NULL,
        Quantity              DECIMAL(19,4) NOT NULL,
        ConversionToBase      DECIMAL(19,6) NOT NULL,
        QuantityBase          DECIMAL(19,4) NOT NULL,
        UnitPrice             DECIMAL(19,4) NOT NULL,
        GrossAmount           DECIMAL(19,2) NOT NULL,
        DiscountAmount        DECIMAL(19,2) NOT NULL CONSTRAINT DF_SaleDetails_Discount DEFAULT (0),
        PromotionId           INT NULL,
        PromotionCodeSnapshot NVARCHAR(40) NULL,
        PromotionNameSnapshot NVARCHAR(150) NULL,
        TaxRateId             INT NULL,
        TaxRatePercentSnapshot DECIMAL(9,4) NOT NULL,
        IsTaxInclusive        BIT NOT NULL,
        TaxAmount             DECIMAL(19,2) NOT NULL,
        LineTotalAmount       DECIMAL(19,2) NOT NULL,
        UnitCostAtSale        DECIMAL(19,4) NOT NULL,
        CostAmount            DECIMAL(19,2) NOT NULL,
        CONSTRAINT UQ_SaleDetails_SaleLine UNIQUE (SaleId, LineNumber),
        CONSTRAINT CK_SaleDetails_Quantities CHECK (LineNumber > 0 AND Quantity > 0 AND ConversionToBase > 0 AND QuantityBase > 0),
        CONSTRAINT CK_SaleDetails_Amounts CHECK
            (UnitPrice >= 0 AND GrossAmount >= 0 AND DiscountAmount >= 0 AND DiscountAmount <= GrossAmount
             AND TaxRatePercentSnapshot >= 0 AND TaxRatePercentSnapshot <= 100
             AND TaxAmount >= 0 AND LineTotalAmount >= 0 AND UnitCostAtSale >= 0 AND CostAmount >= 0),
        CONSTRAINT FK_SaleDetails_Sales FOREIGN KEY (SaleId) REFERENCES dbo.Sales(SaleId),
        CONSTRAINT FK_SaleDetails_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
        CONSTRAINT FK_SaleDetails_Units FOREIGN KEY (UnitId) REFERENCES dbo.Units(UnitId),
        CONSTRAINT FK_SaleDetails_Promotions FOREIGN KEY (PromotionId) REFERENCES dbo.Promotions(PromotionId),
        CONSTRAINT FK_SaleDetails_TaxRates FOREIGN KEY (TaxRateId) REFERENCES dbo.TaxRates(TaxRateId)
    );

    CREATE TABLE dbo.SalePayments
    (
        SalePaymentId         BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SalePayments PRIMARY KEY,
        SaleId                BIGINT NOT NULL,
        PaymentMethodId       INT NOT NULL,
        Amount                DECIMAL(19,2) NOT NULL,
        TenderedAmount        DECIMAL(19,2) NULL,
        ChangeAmount          DECIMAL(19,2) NOT NULL CONSTRAINT DF_SalePayments_Change DEFAULT (0),
        PaymentReference      NVARCHAR(100) NULL,
        PaidAt                DATETIME2(3) NOT NULL CONSTRAINT DF_SalePayments_PaidAt DEFAULT (SYSUTCDATETIME()),
        ReceivedByUserId      INT NOT NULL,
        CONSTRAINT CK_SalePayments_Amounts CHECK
            (Amount > 0 AND ChangeAmount >= 0 AND (TenderedAmount IS NULL OR TenderedAmount >= Amount)),
        CONSTRAINT FK_SalePayments_Sales FOREIGN KEY (SaleId) REFERENCES dbo.Sales(SaleId),
        CONSTRAINT FK_SalePayments_Methods FOREIGN KEY (PaymentMethodId) REFERENCES dbo.PaymentMethods(PaymentMethodId),
        CONSTRAINT FK_SalePayments_ReceivedBy FOREIGN KEY (ReceivedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.SaleReturns
    (
        SaleReturnId          BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SaleReturns PRIMARY KEY,
        ReturnNumber          NVARCHAR(40) NOT NULL,
        SaleId                BIGINT NOT NULL,
        ReturnStatus          NVARCHAR(20) NOT NULL CONSTRAINT DF_SaleReturns_Status DEFAULT (N'Draft'),
        ReturnedAt            DATETIME2(3) NOT NULL CONSTRAINT DF_SaleReturns_ReturnedAt DEFAULT (SYSUTCDATETIME()),
        Reason                NVARCHAR(500) NOT NULL,
        SubtotalAmount        DECIMAL(19,2) NOT NULL CONSTRAINT DF_SaleReturns_Subtotal DEFAULT (0),
        TaxAmount             DECIMAL(19,2) NOT NULL CONSTRAINT DF_SaleReturns_Tax DEFAULT (0),
        RefundAmount          DECIMAL(19,2) NOT NULL CONSTRAINT DF_SaleReturns_Refund DEFAULT (0),
        CreatedByUserId       INT NOT NULL,
        CompletedAt           DATETIME2(3) NULL,
        CompletedByUserId     INT NULL,
        CONSTRAINT UQ_SaleReturns_ReturnNumber UNIQUE (ReturnNumber),
        CONSTRAINT CK_SaleReturns_Status CHECK (ReturnStatus IN (N'Draft', N'Completed', N'Cancelled')),
        CONSTRAINT CK_SaleReturns_Amounts CHECK (SubtotalAmount >= 0 AND TaxAmount >= 0 AND RefundAmount >= 0),
        CONSTRAINT CK_SaleReturns_Completion CHECK
            ((ReturnStatus = N'Draft' AND CompletedAt IS NULL)
             OR (ReturnStatus IN (N'Completed', N'Cancelled') AND CompletedAt IS NOT NULL)),
        CONSTRAINT FK_SaleReturns_Sales FOREIGN KEY (SaleId) REFERENCES dbo.Sales(SaleId),
        CONSTRAINT FK_SaleReturns_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_SaleReturns_CompletedBy FOREIGN KEY (CompletedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.SaleReturnDetails
    (
        SaleReturnDetailId    BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SaleReturnDetails PRIMARY KEY,
        SaleReturnId          BIGINT NOT NULL,
        SaleDetailId          BIGINT NOT NULL,
        LineNumber            SMALLINT NOT NULL,
        ProductId             BIGINT NOT NULL,
        ProductSKU            NVARCHAR(50) NOT NULL,
        ProductName           NVARCHAR(200) NOT NULL,
        UnitId                INT NOT NULL,
        ReturnQuantity        DECIMAL(19,4) NOT NULL,
        ConversionToBase      DECIMAL(19,6) NOT NULL,
        ReturnQuantityBase    DECIMAL(19,4) NOT NULL,
        UnitPriceAtSale       DECIMAL(19,4) NOT NULL,
        DiscountAmount        DECIMAL(19,2) NOT NULL,
        TaxRatePercentSnapshot DECIMAL(9,4) NOT NULL,
        IsTaxInclusive        BIT NOT NULL,
        TaxAmount             DECIMAL(19,2) NOT NULL,
        RefundAmount          DECIMAL(19,2) NOT NULL,
        UnitCostAtSale        DECIMAL(19,4) NOT NULL,
        CostAmount            DECIMAL(19,2) NOT NULL,
        CONSTRAINT UQ_SaleReturnDetails_ReturnLine UNIQUE (SaleReturnId, LineNumber),
        CONSTRAINT UQ_SaleReturnDetails_ReturnSaleLine UNIQUE (SaleReturnId, SaleDetailId),
        CONSTRAINT CK_SaleReturnDetails_Quantities CHECK
            (LineNumber > 0 AND ReturnQuantity > 0 AND ConversionToBase > 0 AND ReturnQuantityBase > 0),
        CONSTRAINT CK_SaleReturnDetails_Amounts CHECK
            (UnitPriceAtSale >= 0 AND DiscountAmount >= 0 AND TaxRatePercentSnapshot >= 0 AND TaxRatePercentSnapshot <= 100
             AND TaxAmount >= 0 AND RefundAmount >= 0 AND UnitCostAtSale >= 0 AND CostAmount >= 0),
        CONSTRAINT FK_SaleReturnDetails_Returns FOREIGN KEY (SaleReturnId) REFERENCES dbo.SaleReturns(SaleReturnId),
        CONSTRAINT FK_SaleReturnDetails_SaleDetails FOREIGN KEY (SaleDetailId) REFERENCES dbo.SaleDetails(SaleDetailId),
        CONSTRAINT FK_SaleReturnDetails_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
        CONSTRAINT FK_SaleReturnDetails_Units FOREIGN KEY (UnitId) REFERENCES dbo.Units(UnitId)
    );

    CREATE TABLE dbo.SaleReturnPayments
    (
        SaleReturnPaymentId   BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SaleReturnPayments PRIMARY KEY,
        SaleReturnId          BIGINT NOT NULL,
        PaymentMethodId       INT NOT NULL,
        Amount                DECIMAL(19,2) NOT NULL,
        PaymentReference      NVARCHAR(100) NULL,
        PaidAt                DATETIME2(3) NOT NULL CONSTRAINT DF_SaleReturnPayments_PaidAt DEFAULT (SYSUTCDATETIME()),
        ProcessedByUserId     INT NOT NULL,
        CONSTRAINT CK_SaleReturnPayments_Amount CHECK (Amount > 0),
        CONSTRAINT FK_SaleReturnPayments_Returns FOREIGN KEY (SaleReturnId) REFERENCES dbo.SaleReturns(SaleReturnId),
        CONSTRAINT FK_SaleReturnPayments_Methods FOREIGN KEY (PaymentMethodId) REFERENCES dbo.PaymentMethods(PaymentMethodId),
        CONSTRAINT FK_SaleReturnPayments_ProcessedBy FOREIGN KEY (ProcessedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.SaleCancellations
    (
        SaleCancellationId    BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SaleCancellations PRIMARY KEY,
        CancellationNumber   NVARCHAR(40) NOT NULL,
        SaleId                BIGINT NOT NULL,
        Reason                NVARCHAR(500) NOT NULL,
        CancelledAt           DATETIME2(3) NOT NULL CONSTRAINT DF_SaleCancellations_CancelledAt DEFAULT (SYSUTCDATETIME()),
        CancelledByUserId     INT NOT NULL,
        CONSTRAINT UQ_SaleCancellations_Number UNIQUE (CancellationNumber),
        CONSTRAINT UQ_SaleCancellations_Sale UNIQUE (SaleId),
        CONSTRAINT FK_SaleCancellations_Sales FOREIGN KEY (SaleId) REFERENCES dbo.Sales(SaleId),
        CONSTRAINT FK_SaleCancellations_CancelledBy FOREIGN KEY (CancelledByUserId) REFERENCES dbo.Users(UserId)
    );

    /* Purchasing and receiving; received quantities are maintained in the posting transaction. */
    CREATE TABLE dbo.PurchaseOrders
    (
        PurchaseOrderId       BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PurchaseOrders PRIMARY KEY,
        PurchaseOrderNumber   NVARCHAR(40) NOT NULL,
        SupplierId            INT NOT NULL,
        OrderStatus           NVARCHAR(20) NOT NULL CONSTRAINT DF_PurchaseOrders_Status DEFAULT (N'Draft'),
        OrderedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_PurchaseOrders_OrderedAt DEFAULT (SYSUTCDATETIME()),
        ExpectedAt            DATETIME2(3) NULL,
        CurrencyCode          CHAR(3) NOT NULL CONSTRAINT DF_PurchaseOrders_Currency DEFAULT ('THB'),
        SubtotalAmount        DECIMAL(19,2) NOT NULL CONSTRAINT DF_PurchaseOrders_Subtotal DEFAULT (0),
        TaxAmount             DECIMAL(19,2) NOT NULL CONSTRAINT DF_PurchaseOrders_Tax DEFAULT (0),
        TotalAmount           DECIMAL(19,2) NOT NULL CONSTRAINT DF_PurchaseOrders_Total DEFAULT (0),
        Notes                 NVARCHAR(1000) NULL,
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_PurchaseOrders_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NOT NULL,
        UpdatedAt             DATETIME2(3) NULL,
        UpdatedByUserId       INT NULL,
        ApprovedAt            DATETIME2(3) NULL,
        ApprovedByUserId      INT NULL,
        CONSTRAINT UQ_PurchaseOrders_Number UNIQUE (PurchaseOrderNumber),
        CONSTRAINT CK_PurchaseOrders_Status CHECK
            (OrderStatus IN (N'Draft', N'Approved', N'PartiallyReceived', N'FullyReceived', N'Cancelled')),
        CONSTRAINT CK_PurchaseOrders_Amounts CHECK (SubtotalAmount >= 0 AND TaxAmount >= 0 AND TotalAmount >= 0),
        CONSTRAINT FK_PurchaseOrders_Suppliers FOREIGN KEY (SupplierId) REFERENCES dbo.Suppliers(SupplierId),
        CONSTRAINT FK_PurchaseOrders_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_PurchaseOrders_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_PurchaseOrders_ApprovedBy FOREIGN KEY (ApprovedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.PurchaseOrderDetails
    (
        PurchaseOrderDetailId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PurchaseOrderDetails PRIMARY KEY,
        PurchaseOrderId       BIGINT NOT NULL,
        LineNumber            SMALLINT NOT NULL,
        ProductId             BIGINT NOT NULL,
        ProductSKU            NVARCHAR(50) NOT NULL,
        ProductName           NVARCHAR(200) NOT NULL,
        UnitId                INT NOT NULL,
        QuantityOrdered       DECIMAL(19,4) NOT NULL,
        ConversionToBase      DECIMAL(19,6) NOT NULL,
        QuantityOrderedBase   DECIMAL(19,4) NOT NULL,
        QuantityReceivedBase  DECIMAL(19,4) NOT NULL CONSTRAINT DF_PurchaseOrderDetails_Received DEFAULT (0),
        QuantityOpenBase      AS (QuantityOrderedBase - QuantityReceivedBase) PERSISTED,
        UnitCost              DECIMAL(19,4) NOT NULL,
        LineSubtotal          DECIMAL(19,2) NOT NULL,
        TaxRatePercentSnapshot DECIMAL(9,4) NOT NULL CONSTRAINT DF_PurchaseOrderDetails_TaxRate DEFAULT (0),
        TaxAmount             DECIMAL(19,2) NOT NULL CONSTRAINT DF_PurchaseOrderDetails_Tax DEFAULT (0),
        CONSTRAINT UQ_PurchaseOrderDetails_Line UNIQUE (PurchaseOrderId, LineNumber),
        CONSTRAINT CK_PurchaseOrderDetails_Quantities CHECK
            (LineNumber > 0 AND QuantityOrdered > 0 AND ConversionToBase > 0 AND QuantityOrderedBase > 0
             AND QuantityReceivedBase >= 0 AND QuantityReceivedBase <= QuantityOrderedBase),
        CONSTRAINT CK_PurchaseOrderDetails_Amounts CHECK
            (UnitCost >= 0 AND LineSubtotal >= 0 AND TaxRatePercentSnapshot >= 0
             AND TaxRatePercentSnapshot <= 100 AND TaxAmount >= 0),
        CONSTRAINT FK_PurchaseOrderDetails_Orders FOREIGN KEY (PurchaseOrderId) REFERENCES dbo.PurchaseOrders(PurchaseOrderId),
        CONSTRAINT FK_PurchaseOrderDetails_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
        CONSTRAINT FK_PurchaseOrderDetails_Units FOREIGN KEY (UnitId) REFERENCES dbo.Units(UnitId)
    );

    CREATE TABLE dbo.GoodsReceipts
    (
        GoodsReceiptId        BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_GoodsReceipts PRIMARY KEY,
        GoodsReceiptNumber    NVARCHAR(40) NOT NULL,
        PurchaseOrderId       BIGINT NULL,
        SupplierId            INT NOT NULL,
        WarehouseId           INT NOT NULL,
        ReceiptStatus         NVARCHAR(20) NOT NULL CONSTRAINT DF_GoodsReceipts_Status DEFAULT (N'Draft'),
        ReceivedAt            DATETIME2(3) NOT NULL CONSTRAINT DF_GoodsReceipts_ReceivedAt DEFAULT (SYSUTCDATETIME()),
        SupplierDocumentNumber NVARCHAR(60) NULL,
        SubtotalAmount        DECIMAL(19,2) NOT NULL CONSTRAINT DF_GoodsReceipts_Subtotal DEFAULT (0),
        TaxAmount             DECIMAL(19,2) NOT NULL CONSTRAINT DF_GoodsReceipts_Tax DEFAULT (0),
        TotalAmount           DECIMAL(19,2) NOT NULL CONSTRAINT DF_GoodsReceipts_Total DEFAULT (0),
        CreatedByUserId       INT NOT NULL,
        PostedAt              DATETIME2(3) NULL,
        PostedByUserId        INT NULL,
        CONSTRAINT UQ_GoodsReceipts_Number UNIQUE (GoodsReceiptNumber),
        CONSTRAINT CK_GoodsReceipts_Status CHECK (ReceiptStatus IN (N'Draft', N'Posted', N'Cancelled')),
        CONSTRAINT CK_GoodsReceipts_Amounts CHECK (SubtotalAmount >= 0 AND TaxAmount >= 0 AND TotalAmount >= 0),
        CONSTRAINT CK_GoodsReceipts_Posting CHECK
            ((ReceiptStatus = N'Draft' AND PostedAt IS NULL)
             OR (ReceiptStatus IN (N'Posted', N'Cancelled') AND PostedAt IS NOT NULL)),
        CONSTRAINT FK_GoodsReceipts_PurchaseOrders FOREIGN KEY (PurchaseOrderId) REFERENCES dbo.PurchaseOrders(PurchaseOrderId),
        CONSTRAINT FK_GoodsReceipts_Suppliers FOREIGN KEY (SupplierId) REFERENCES dbo.Suppliers(SupplierId),
        CONSTRAINT FK_GoodsReceipts_Warehouses FOREIGN KEY (WarehouseId) REFERENCES dbo.Warehouses(WarehouseId),
        CONSTRAINT FK_GoodsReceipts_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_GoodsReceipts_PostedBy FOREIGN KEY (PostedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.GoodsReceiptDetails
    (
        GoodsReceiptDetailId  BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_GoodsReceiptDetails PRIMARY KEY,
        GoodsReceiptId        BIGINT NOT NULL,
        PurchaseOrderDetailId BIGINT NULL,
        LineNumber            SMALLINT NOT NULL,
        ProductId             BIGINT NOT NULL,
        ProductSKU            NVARCHAR(50) NOT NULL,
        ProductName           NVARCHAR(200) NOT NULL,
        UnitId                INT NOT NULL,
        QuantityReceived      DECIMAL(19,4) NOT NULL,
        ConversionToBase      DECIMAL(19,6) NOT NULL,
        QuantityReceivedBase  DECIMAL(19,4) NOT NULL,
        ActualUnitCost        DECIMAL(19,4) NOT NULL,
        LineSubtotal          DECIMAL(19,2) NOT NULL,
        TaxRatePercentSnapshot DECIMAL(9,4) NOT NULL CONSTRAINT DF_GoodsReceiptDetails_TaxRate DEFAULT (0),
        TaxAmount             DECIMAL(19,2) NOT NULL CONSTRAINT DF_GoodsReceiptDetails_Tax DEFAULT (0),
        TotalCostAmount       DECIMAL(19,2) NOT NULL,
        CONSTRAINT UQ_GoodsReceiptDetails_Line UNIQUE (GoodsReceiptId, LineNumber),
        CONSTRAINT CK_GoodsReceiptDetails_Quantities CHECK
            (LineNumber > 0 AND QuantityReceived > 0 AND ConversionToBase > 0 AND QuantityReceivedBase > 0),
        CONSTRAINT CK_GoodsReceiptDetails_Amounts CHECK
            (ActualUnitCost >= 0 AND LineSubtotal >= 0 AND TaxRatePercentSnapshot >= 0
             AND TaxRatePercentSnapshot <= 100 AND TaxAmount >= 0 AND TotalCostAmount >= 0),
        CONSTRAINT FK_GoodsReceiptDetails_Receipts FOREIGN KEY (GoodsReceiptId) REFERENCES dbo.GoodsReceipts(GoodsReceiptId),
        CONSTRAINT FK_GoodsReceiptDetails_PurchaseOrderDetails FOREIGN KEY (PurchaseOrderDetailId) REFERENCES dbo.PurchaseOrderDetails(PurchaseOrderDetailId),
        CONSTRAINT FK_GoodsReceiptDetails_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
        CONSTRAINT FK_GoodsReceiptDetails_Units FOREIGN KEY (UnitId) REFERENCES dbo.Units(UnitId)
    );

    /* Stock operations. Each posted source detail has explicit, enforceable FK provenance. */
    CREATE TABLE dbo.StockBalances
    (
        StockBalanceId        BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockBalances PRIMARY KEY,
        ProductId             BIGINT NOT NULL,
        WarehouseId           INT NOT NULL,
        QuantityOnHandBase    DECIMAL(19,4) NOT NULL CONSTRAINT DF_StockBalances_Qty DEFAULT (0),
        ReservedQuantityBase  DECIMAL(19,4) NOT NULL CONSTRAINT DF_StockBalances_Reserved DEFAULT (0),
        AverageUnitCost       DECIMAL(19,4) NOT NULL CONSTRAINT DF_StockBalances_AverageCost DEFAULT (0),
        InventoryValue        DECIMAL(19,2) NOT NULL CONSTRAINT DF_StockBalances_Value DEFAULT (0),
        LastMovementAt        DATETIME2(3) NULL,
        RowVersion            ROWVERSION NOT NULL,
        UpdatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_StockBalances_UpdatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_StockBalances_ProductWarehouse UNIQUE (ProductId, WarehouseId),
        CONSTRAINT CK_StockBalances_NonNegative CHECK
            (QuantityOnHandBase >= 0 AND ReservedQuantityBase >= 0 AND ReservedQuantityBase <= QuantityOnHandBase
             AND AverageUnitCost >= 0 AND InventoryValue >= 0),
        CONSTRAINT FK_StockBalances_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
        CONSTRAINT FK_StockBalances_Warehouses FOREIGN KEY (WarehouseId) REFERENCES dbo.Warehouses(WarehouseId)
    );

    CREATE TABLE dbo.StockAdjustments
    (
        StockAdjustmentId     BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockAdjustments PRIMARY KEY,
        AdjustmentNumber      NVARCHAR(40) NOT NULL,
        WarehouseId           INT NOT NULL,
        AdjustmentStatus      NVARCHAR(20) NOT NULL CONSTRAINT DF_StockAdjustments_Status DEFAULT (N'Draft'),
        Reason                NVARCHAR(500) NOT NULL,
        AdjustedAt            DATETIME2(3) NOT NULL CONSTRAINT DF_StockAdjustments_AdjustedAt DEFAULT (SYSUTCDATETIME()),
        CreatedByUserId       INT NOT NULL,
        PostedAt              DATETIME2(3) NULL,
        PostedByUserId        INT NULL,
        CONSTRAINT UQ_StockAdjustments_Number UNIQUE (AdjustmentNumber),
        CONSTRAINT CK_StockAdjustments_Status CHECK (AdjustmentStatus IN (N'Draft', N'Posted', N'Cancelled')),
        CONSTRAINT CK_StockAdjustments_Posting CHECK
            ((AdjustmentStatus = N'Draft' AND PostedAt IS NULL)
             OR (AdjustmentStatus IN (N'Posted', N'Cancelled') AND PostedAt IS NOT NULL)),
        CONSTRAINT FK_StockAdjustments_Warehouses FOREIGN KEY (WarehouseId) REFERENCES dbo.Warehouses(WarehouseId),
        CONSTRAINT FK_StockAdjustments_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_StockAdjustments_PostedBy FOREIGN KEY (PostedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.StockAdjustmentDetails
    (
        StockAdjustmentDetailId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockAdjustmentDetails PRIMARY KEY,
        StockAdjustmentId     BIGINT NOT NULL,
        LineNumber            SMALLINT NOT NULL,
        ProductId             BIGINT NOT NULL,
        QuantityChangeBase    DECIMAL(19,4) NOT NULL,
        UnitCostAtAdjustment  DECIMAL(19,4) NOT NULL,
        InventoryValueChange  DECIMAL(19,2) NOT NULL,
        Reason                NVARCHAR(300) NULL,
        CONSTRAINT UQ_StockAdjustmentDetails_Line UNIQUE (StockAdjustmentId, LineNumber),
        CONSTRAINT CK_StockAdjustmentDetails_Values CHECK
            (LineNumber > 0 AND QuantityChangeBase <> 0 AND UnitCostAtAdjustment >= 0),
        CONSTRAINT FK_StockAdjustmentDetails_Adjustments FOREIGN KEY (StockAdjustmentId) REFERENCES dbo.StockAdjustments(StockAdjustmentId),
        CONSTRAINT FK_StockAdjustmentDetails_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId)
    );

    CREATE TABLE dbo.StockCounts
    (
        StockCountId          BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockCounts PRIMARY KEY,
        CountNumber           NVARCHAR(40) NOT NULL,
        WarehouseId           INT NOT NULL,
        CountStatus           NVARCHAR(20) NOT NULL CONSTRAINT DF_StockCounts_Status DEFAULT (N'Draft'),
        StartedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_StockCounts_StartedAt DEFAULT (SYSUTCDATETIME()),
        CompletedAt           DATETIME2(3) NULL,
        Reason                NVARCHAR(500) NULL,
        CreatedByUserId       INT NOT NULL,
        PostedByUserId        INT NULL,
        CONSTRAINT UQ_StockCounts_Number UNIQUE (CountNumber),
        CONSTRAINT CK_StockCounts_Status CHECK (CountStatus IN (N'Draft', N'Counting', N'Posted', N'Cancelled')),
        CONSTRAINT CK_StockCounts_PostedAt CHECK
            ((CountStatus IN (N'Posted', N'Cancelled') AND CompletedAt IS NOT NULL AND PostedByUserId IS NOT NULL)
             OR (CountStatus IN (N'Draft', N'Counting') AND CompletedAt IS NULL)),
        CONSTRAINT FK_StockCounts_Warehouses FOREIGN KEY (WarehouseId) REFERENCES dbo.Warehouses(WarehouseId),
        CONSTRAINT FK_StockCounts_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_StockCounts_PostedBy FOREIGN KEY (PostedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.StockCountDetails
    (
        StockCountDetailId    BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockCountDetails PRIMARY KEY,
        StockCountId          BIGINT NOT NULL,
        ProductId             BIGINT NOT NULL,
        SystemQuantityBase    DECIMAL(19,4) NOT NULL,
        CountedQuantityBase   DECIMAL(19,4) NOT NULL,
        VarianceQuantityBase  AS (CountedQuantityBase - SystemQuantityBase) PERSISTED,
        UnitCostAtCount       DECIMAL(19,4) NOT NULL,
        CountedAt             DATETIME2(3) NULL,
        CountedByUserId       INT NULL,
        CONSTRAINT UQ_StockCountDetails_Product UNIQUE (StockCountId, ProductId),
        CONSTRAINT CK_StockCountDetails_Values CHECK
            (SystemQuantityBase >= 0 AND CountedQuantityBase >= 0 AND UnitCostAtCount >= 0),
        CONSTRAINT FK_StockCountDetails_Counts FOREIGN KEY (StockCountId) REFERENCES dbo.StockCounts(StockCountId),
        CONSTRAINT FK_StockCountDetails_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
        CONSTRAINT FK_StockCountDetails_CountedBy FOREIGN KEY (CountedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.StockTransfers
    (
        StockTransferId       BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockTransfers PRIMARY KEY,
        TransferNumber        NVARCHAR(40) NOT NULL,
        SourceWarehouseId     INT NOT NULL,
        DestinationWarehouseId INT NOT NULL,
        TransferStatus        NVARCHAR(20) NOT NULL CONSTRAINT DF_StockTransfers_Status DEFAULT (N'Draft'),
        TransferredAt         DATETIME2(3) NOT NULL CONSTRAINT DF_StockTransfers_TransferredAt DEFAULT (SYSUTCDATETIME()),
        Reason                NVARCHAR(500) NULL,
        CreatedByUserId       INT NOT NULL,
        CompletedAt           DATETIME2(3) NULL,
        CompletedByUserId     INT NULL,
        CONSTRAINT UQ_StockTransfers_Number UNIQUE (TransferNumber),
        CONSTRAINT CK_StockTransfers_DifferentWarehouses CHECK (SourceWarehouseId <> DestinationWarehouseId),
        CONSTRAINT CK_StockTransfers_Status CHECK (TransferStatus IN (N'Draft', N'Completed', N'Cancelled')),
        CONSTRAINT CK_StockTransfers_Completion CHECK
            ((TransferStatus = N'Draft' AND CompletedAt IS NULL)
             OR (TransferStatus IN (N'Completed', N'Cancelled') AND CompletedAt IS NOT NULL)),
        CONSTRAINT FK_StockTransfers_SourceWarehouse FOREIGN KEY (SourceWarehouseId) REFERENCES dbo.Warehouses(WarehouseId),
        CONSTRAINT FK_StockTransfers_DestinationWarehouse FOREIGN KEY (DestinationWarehouseId) REFERENCES dbo.Warehouses(WarehouseId),
        CONSTRAINT FK_StockTransfers_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId),
        CONSTRAINT FK_StockTransfers_CompletedBy FOREIGN KEY (CompletedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.StockTransferDetails
    (
        StockTransferDetailId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockTransferDetails PRIMARY KEY,
        StockTransferId       BIGINT NOT NULL,
        LineNumber            SMALLINT NOT NULL,
        ProductId             BIGINT NOT NULL,
        QuantityBase          DECIMAL(19,4) NOT NULL,
        UnitCostAtTransfer    DECIMAL(19,4) NOT NULL,
        CONSTRAINT UQ_StockTransferDetails_Line UNIQUE (StockTransferId, LineNumber),
        CONSTRAINT CK_StockTransferDetails_Values CHECK
            (LineNumber > 0 AND QuantityBase > 0 AND UnitCostAtTransfer >= 0),
        CONSTRAINT FK_StockTransferDetails_Transfers FOREIGN KEY (StockTransferId) REFERENCES dbo.StockTransfers(StockTransferId),
        CONSTRAINT FK_StockTransferDetails_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId)
    );

    CREATE TABLE dbo.StockTransactions
    (
        StockTransactionId   BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StockTransactions PRIMARY KEY,
        OperationKey          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_StockTransactions_OperationKey DEFAULT (NEWID()),
        WarehouseId           INT NOT NULL,
        ProductId             BIGINT NOT NULL,
        TransactionType       NVARCHAR(30) NOT NULL,
        TransactionAt         DATETIME2(3) NOT NULL CONSTRAINT DF_StockTransactions_At DEFAULT (SYSUTCDATETIME()),
        QuantityDeltaBase     DECIMAL(19,4) NOT NULL,
        UnitCost              DECIMAL(19,4) NOT NULL,
        InventoryValueDelta   DECIMAL(19,2) NOT NULL,
        QuantityOnHandAfter   DECIMAL(19,4) NOT NULL,
        AverageUnitCostAfter  DECIMAL(19,4) NOT NULL,
        InventoryValueAfter   DECIMAL(19,2) NOT NULL,
        SaleDetailId          BIGINT NULL,
        SaleReturnDetailId    BIGINT NULL,
        GoodsReceiptDetailId  BIGINT NULL,
        StockAdjustmentDetailId BIGINT NULL,
        StockCountDetailId    BIGINT NULL,
        StockTransferDetailId BIGINT NULL,
        ReversesStockTransactionId BIGINT NULL,
        CreatedByUserId       INT NULL,
        CreatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_StockTransactions_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_StockTransactions_OperationKey UNIQUE (OperationKey),
        CONSTRAINT CK_StockTransactions_Type CHECK
            (TransactionType IN
             (N'PurchaseReceipt', N'Sale', N'SaleReturn', N'AdjustmentIncrease', N'AdjustmentDecrease',
              N'CountIncrease', N'CountDecrease', N'TransferIn', N'TransferOut', N'Reversal')),
        CONSTRAINT CK_StockTransactions_Values CHECK
            (QuantityDeltaBase <> 0 AND UnitCost >= 0 AND QuantityOnHandAfter >= 0
             AND AverageUnitCostAfter >= 0 AND InventoryValueAfter >= 0),
        CONSTRAINT CK_StockTransactions_Source CHECK
            ((CASE WHEN SaleDetailId IS NULL THEN 0 ELSE 1 END
             + CASE WHEN SaleReturnDetailId IS NULL THEN 0 ELSE 1 END
             + CASE WHEN GoodsReceiptDetailId IS NULL THEN 0 ELSE 1 END
             + CASE WHEN StockAdjustmentDetailId IS NULL THEN 0 ELSE 1 END
             + CASE WHEN StockCountDetailId IS NULL THEN 0 ELSE 1 END
             + CASE WHEN StockTransferDetailId IS NULL THEN 0 ELSE 1 END) = 1),
        CONSTRAINT CK_StockTransactions_Reversal CHECK
            ((TransactionType = N'Reversal' AND ReversesStockTransactionId IS NOT NULL)
             OR (TransactionType <> N'Reversal' AND ReversesStockTransactionId IS NULL)),
        CONSTRAINT FK_StockTransactions_Warehouses FOREIGN KEY (WarehouseId) REFERENCES dbo.Warehouses(WarehouseId),
        CONSTRAINT FK_StockTransactions_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId),
        CONSTRAINT FK_StockTransactions_SaleDetails FOREIGN KEY (SaleDetailId) REFERENCES dbo.SaleDetails(SaleDetailId),
        CONSTRAINT FK_StockTransactions_SaleReturnDetails FOREIGN KEY (SaleReturnDetailId) REFERENCES dbo.SaleReturnDetails(SaleReturnDetailId),
        CONSTRAINT FK_StockTransactions_GoodsReceiptDetails FOREIGN KEY (GoodsReceiptDetailId) REFERENCES dbo.GoodsReceiptDetails(GoodsReceiptDetailId),
        CONSTRAINT FK_StockTransactions_StockAdjustmentDetails FOREIGN KEY (StockAdjustmentDetailId) REFERENCES dbo.StockAdjustmentDetails(StockAdjustmentDetailId),
        CONSTRAINT FK_StockTransactions_StockCountDetails FOREIGN KEY (StockCountDetailId) REFERENCES dbo.StockCountDetails(StockCountDetailId),
        CONSTRAINT FK_StockTransactions_StockTransferDetails FOREIGN KEY (StockTransferDetailId) REFERENCES dbo.StockTransferDetails(StockTransferDetailId),
        CONSTRAINT FK_StockTransactions_Reverses FOREIGN KEY (ReversesStockTransactionId) REFERENCES dbo.StockTransactions(StockTransactionId),
        CONSTRAINT FK_StockTransactions_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
    );
    CREATE UNIQUE INDEX UX_StockTransactions_OneReversal
        ON dbo.StockTransactions(ReversesStockTransactionId)
        WHERE ReversesStockTransactionId IS NOT NULL;
    CREATE UNIQUE INDEX UX_StockTransactions_SaleDetail
        ON dbo.StockTransactions(SaleDetailId)
        WHERE SaleDetailId IS NOT NULL AND TransactionType <> N'Reversal';
    CREATE UNIQUE INDEX UX_StockTransactions_SaleReturnDetail
        ON dbo.StockTransactions(SaleReturnDetailId)
        WHERE SaleReturnDetailId IS NOT NULL AND TransactionType <> N'Reversal';
    CREATE UNIQUE INDEX UX_StockTransactions_GoodsReceiptDetail
        ON dbo.StockTransactions(GoodsReceiptDetailId)
        WHERE GoodsReceiptDetailId IS NOT NULL AND TransactionType <> N'Reversal';
    CREATE UNIQUE INDEX UX_StockTransactions_AdjustmentDetail
        ON dbo.StockTransactions(StockAdjustmentDetailId)
        WHERE StockAdjustmentDetailId IS NOT NULL AND TransactionType <> N'Reversal';
    CREATE UNIQUE INDEX UX_StockTransactions_CountDetail
        ON dbo.StockTransactions(StockCountDetailId)
        WHERE StockCountDetailId IS NOT NULL AND TransactionType <> N'Reversal';
    CREATE UNIQUE INDEX UX_StockTransactions_TransferDetailType
        ON dbo.StockTransactions(StockTransferDetailId, TransactionType)
        WHERE StockTransferDetailId IS NOT NULL AND TransactionType <> N'Reversal';

    /* Cash ledger and close-out snapshots. Every source payment can post to the ledger once. */
    CREATE TABLE dbo.CashTransactions
    (
        CashTransactionId     BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CashTransactions PRIMARY KEY,
        TransactionNumber     NVARCHAR(40) NOT NULL,
        CashShiftId           BIGINT NOT NULL,
        CashRegisterId        INT NOT NULL,
        PaymentMethodId       INT NOT NULL,
        TransactionType       NVARCHAR(20) NOT NULL,
        Direction             CHAR(3) NOT NULL,
        Amount                DECIMAL(19,2) NOT NULL,
        OccurredAt            DATETIME2(3) NOT NULL CONSTRAINT DF_CashTransactions_At DEFAULT (SYSUTCDATETIME()),
        SalePaymentId         BIGINT NULL,
        SaleReturnPaymentId   BIGINT NULL,
        Reason                NVARCHAR(300) NULL,
        CreatedByUserId       INT NOT NULL,
        CONSTRAINT UQ_CashTransactions_Number UNIQUE (TransactionNumber),
        CONSTRAINT CK_CashTransactions_Type CHECK
            ((TransactionType = N'SalePayment' AND Direction = 'IN' AND SalePaymentId IS NOT NULL AND SaleReturnPaymentId IS NULL AND Reason IS NULL)
             OR (TransactionType = N'SaleRefund' AND Direction = 'OUT' AND SalePaymentId IS NULL AND SaleReturnPaymentId IS NOT NULL AND Reason IS NULL)
             OR (TransactionType = N'Manual' AND Direction IN ('IN', 'OUT') AND SalePaymentId IS NULL AND SaleReturnPaymentId IS NULL AND Reason IS NOT NULL)),
        CONSTRAINT CK_CashTransactions_Amount CHECK (Amount > 0),
        CONSTRAINT FK_CashTransactions_Shifts FOREIGN KEY (CashShiftId) REFERENCES dbo.CashShifts(CashShiftId),
        CONSTRAINT FK_CashTransactions_Registers FOREIGN KEY (CashRegisterId) REFERENCES dbo.CashRegisters(CashRegisterId),
        CONSTRAINT FK_CashTransactions_Methods FOREIGN KEY (PaymentMethodId) REFERENCES dbo.PaymentMethods(PaymentMethodId),
        CONSTRAINT FK_CashTransactions_SalePayments FOREIGN KEY (SalePaymentId) REFERENCES dbo.SalePayments(SalePaymentId),
        CONSTRAINT FK_CashTransactions_ReturnPayments FOREIGN KEY (SaleReturnPaymentId) REFERENCES dbo.SaleReturnPayments(SaleReturnPaymentId),
        CONSTRAINT FK_CashTransactions_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users(UserId)
    );
    CREATE UNIQUE INDEX UX_CashTransactions_SalePayment
        ON dbo.CashTransactions(SalePaymentId) WHERE SalePaymentId IS NOT NULL;
    CREATE UNIQUE INDEX UX_CashTransactions_ReturnPayment
        ON dbo.CashTransactions(SaleReturnPaymentId) WHERE SaleReturnPaymentId IS NOT NULL;

    CREATE TABLE dbo.CashClosings
    (
        CashClosingId         BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CashClosings PRIMARY KEY,
        ClosingNumber         NVARCHAR(40) NOT NULL,
        CashShiftId           BIGINT NOT NULL,
        ClosedAt              DATETIME2(3) NOT NULL CONSTRAINT DF_CashClosings_ClosedAt DEFAULT (SYSUTCDATETIME()),
        ClosedByUserId        INT NOT NULL,
        ExpectedTotal         DECIMAL(19,2) NOT NULL,
        CountedTotal          DECIMAL(19,2) NOT NULL,
        DifferenceTotal       AS (CountedTotal - ExpectedTotal) PERSISTED,
        Notes                 NVARCHAR(500) NULL,
        CONSTRAINT UQ_CashClosings_Number UNIQUE (ClosingNumber),
        CONSTRAINT UQ_CashClosings_Shift UNIQUE (CashShiftId),
        CONSTRAINT CK_CashClosings_Amounts CHECK (ExpectedTotal >= 0 AND CountedTotal >= 0),
        CONSTRAINT FK_CashClosings_Shifts FOREIGN KEY (CashShiftId) REFERENCES dbo.CashShifts(CashShiftId),
        CONSTRAINT FK_CashClosings_ClosedBy FOREIGN KEY (ClosedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.CashClosingDetails
    (
        CashClosingDetailId   BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CashClosingDetails PRIMARY KEY,
        CashClosingId         BIGINT NOT NULL,
        PaymentMethodId       INT NOT NULL,
        ExpectedAmount        DECIMAL(19,2) NOT NULL,
        CountedAmount         DECIMAL(19,2) NOT NULL,
        DifferenceAmount      AS (CountedAmount - ExpectedAmount) PERSISTED,
        CONSTRAINT UQ_CashClosingDetails_Method UNIQUE (CashClosingId, PaymentMethodId),
        CONSTRAINT CK_CashClosingDetails_Amounts CHECK (ExpectedAmount >= 0 AND CountedAmount >= 0),
        CONSTRAINT FK_CashClosingDetails_Closings FOREIGN KEY (CashClosingId) REFERENCES dbo.CashClosings(CashClosingId),
        CONSTRAINT FK_CashClosingDetails_Methods FOREIGN KEY (PaymentMethodId) REFERENCES dbo.PaymentMethods(PaymentMethodId)
    );

    /* Audit payloads must exclude passwords, authentication tokens, and other secrets. */
    CREATE TABLE dbo.SystemSettings
    (
        SettingKey            NVARCHAR(100) NOT NULL CONSTRAINT PK_SystemSettings PRIMARY KEY,
        SettingValue          NVARCHAR(1000) NOT NULL,
        ValueType             NVARCHAR(30) NOT NULL CONSTRAINT DF_SystemSettings_ValueType DEFAULT (N'String'),
        Description           NVARCHAR(500) NULL,
        UpdatedAt             DATETIME2(3) NOT NULL CONSTRAINT DF_SystemSettings_UpdatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedByUserId       INT NULL,
        CONSTRAINT CK_SystemSettings_ValueType CHECK (ValueType IN (N'String', N'Integer', N'Decimal', N'Boolean', N'DateTime')),
        CONSTRAINT FK_SystemSettings_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.AuditLogs
    (
        AuditLogId            BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AuditLogs PRIMARY KEY,
        OccurredAt            DATETIME2(3) NOT NULL CONSTRAINT DF_AuditLogs_OccurredAt DEFAULT (SYSUTCDATETIME()),
        UserId                INT NULL,
        ActionCode            NVARCHAR(40) NOT NULL,
        EntityName            NVARCHAR(128) NOT NULL,
        EntityKey             NVARCHAR(100) NOT NULL,
        CorrelationId         UNIQUEIDENTIFIER NULL,
        OldValuesJson         NVARCHAR(MAX) NULL,
        NewValuesJson         NVARCHAR(MAX) NULL,
        ClientDescription     NVARCHAR(200) NULL,
        CONSTRAINT CK_AuditLogs_Action CHECK
            (ActionCode IN (N'Create', N'Update', N'StatusChange', N'Cancel', N'Return', N'Login', N'Logout', N'PermissionChange')),
        CONSTRAINT CK_AuditLogs_OldJson CHECK (OldValuesJson IS NULL OR ISJSON(OldValuesJson) = 1),
        CONSTRAINT CK_AuditLogs_NewJson CHECK (NewValuesJson IS NULL OR ISJSON(NewValuesJson) = 1),
        CONSTRAINT FK_AuditLogs_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId)
    );

    /* Supporting indexes for common FK lookups, history, and reporting paths. */
    CREATE INDEX IX_Categories_ParentCategoryId ON dbo.Categories(ParentCategoryId);
    CREATE INDEX IX_Customers_GroupName ON dbo.Customers(CustomerGroupId, DisplayName);
    CREATE INDEX IX_Products_CategoryName ON dbo.Products(CategoryId, ProductName);
    CREATE INDEX IX_ProductBarcodes_ProductId ON dbo.ProductBarcodes(ProductId);
    CREATE INDEX IX_ProductUnitConversions_ProductId ON dbo.ProductUnitConversions(ProductId);
    CREATE INDEX IX_ProductPrices_Lookup ON dbo.ProductPrices(ProductId, UnitId, EffectiveFrom DESC);
    CREATE INDEX IX_Promotions_ActiveWindow ON dbo.Promotions(IsActive, StartsAt, EndsAt);
    CREATE INDEX IX_CashShifts_RegisterStatus ON dbo.CashShifts(CashRegisterId, ShiftStatus, OpenedAt DESC);
    CREATE INDEX IX_Sales_SoldAt ON dbo.Sales(SaleStatus, SoldAt);
    CREATE INDEX IX_Sales_CustomerDate ON dbo.Sales(CustomerId, SoldAt DESC);
    CREATE INDEX IX_Sales_EmployeeDate ON dbo.Sales(EmployeeId, SoldAt DESC);
    CREATE INDEX IX_Sales_CashShift ON dbo.Sales(CashShiftId, SoldAt);
    CREATE INDEX IX_SaleDetails_ProductSale ON dbo.SaleDetails(ProductId, SaleId);
    CREATE INDEX IX_SalePayments_SaleId ON dbo.SalePayments(SaleId);
    CREATE INDEX IX_SalePayments_MethodPaidAt ON dbo.SalePayments(PaymentMethodId, PaidAt);
    CREATE INDEX IX_SaleReturns_SaleDate ON dbo.SaleReturns(SaleId, ReturnedAt);
    CREATE INDEX IX_SaleReturnDetails_SaleDetail ON dbo.SaleReturnDetails(SaleDetailId);
    CREATE INDEX IX_SaleReturnPayments_Return ON dbo.SaleReturnPayments(SaleReturnId);
    CREATE INDEX IX_PurchaseOrders_SupplierDate ON dbo.PurchaseOrders(SupplierId, OrderedAt DESC);
    CREATE INDEX IX_PurchaseOrders_StatusDate ON dbo.PurchaseOrders(OrderStatus, OrderedAt);
    CREATE INDEX IX_PurchaseOrderDetails_Product ON dbo.PurchaseOrderDetails(ProductId, PurchaseOrderId);
    CREATE INDEX IX_GoodsReceipts_WarehouseDate ON dbo.GoodsReceipts(WarehouseId, ReceivedAt DESC);
    CREATE INDEX IX_GoodsReceipts_Order ON dbo.GoodsReceipts(PurchaseOrderId);
    CREATE INDEX IX_GoodsReceiptDetails_OrderDetail ON dbo.GoodsReceiptDetails(PurchaseOrderDetailId);
    CREATE INDEX IX_StockBalances_WarehouseProduct ON dbo.StockBalances(WarehouseId, ProductId);
    CREATE INDEX IX_StockAdjustments_WarehouseDate ON dbo.StockAdjustments(WarehouseId, AdjustedAt DESC);
    CREATE INDEX IX_StockAdjustmentDetails_Product ON dbo.StockAdjustmentDetails(ProductId, StockAdjustmentId);
    CREATE INDEX IX_StockCounts_WarehouseStatus ON dbo.StockCounts(WarehouseId, CountStatus, StartedAt DESC);
    CREATE INDEX IX_StockCountDetails_Product ON dbo.StockCountDetails(ProductId, StockCountId);
    CREATE INDEX IX_StockTransfers_SourceDate ON dbo.StockTransfers(SourceWarehouseId, TransferredAt DESC);
    CREATE INDEX IX_StockTransfers_DestinationDate ON dbo.StockTransfers(DestinationWarehouseId, TransferredAt DESC);
    CREATE INDEX IX_StockTransferDetails_Product ON dbo.StockTransferDetails(ProductId, StockTransferId);
    CREATE INDEX IX_StockTransactions_ProductTime ON dbo.StockTransactions(ProductId, TransactionAt DESC, WarehouseId);
    CREATE INDEX IX_StockTransactions_WarehouseTime ON dbo.StockTransactions(WarehouseId, TransactionAt DESC, ProductId);
    CREATE INDEX IX_StockTransactions_SaleDetail ON dbo.StockTransactions(SaleDetailId) WHERE SaleDetailId IS NOT NULL;
    CREATE INDEX IX_StockTransactions_SaleReturnDetail ON dbo.StockTransactions(SaleReturnDetailId) WHERE SaleReturnDetailId IS NOT NULL;
    CREATE INDEX IX_StockTransactions_GoodsReceiptDetail ON dbo.StockTransactions(GoodsReceiptDetailId) WHERE GoodsReceiptDetailId IS NOT NULL;
    CREATE INDEX IX_StockTransactions_AdjustmentDetail ON dbo.StockTransactions(StockAdjustmentDetailId) WHERE StockAdjustmentDetailId IS NOT NULL;
    CREATE INDEX IX_StockTransactions_CountDetail ON dbo.StockTransactions(StockCountDetailId) WHERE StockCountDetailId IS NOT NULL;
    CREATE INDEX IX_StockTransactions_TransferDetail ON dbo.StockTransactions(StockTransferDetailId) WHERE StockTransferDetailId IS NOT NULL;
    CREATE INDEX IX_CashTransactions_ShiftTime ON dbo.CashTransactions(CashShiftId, OccurredAt, PaymentMethodId);
    CREATE INDEX IX_CashTransactions_RegisterTime ON dbo.CashTransactions(CashRegisterId, OccurredAt);
    CREATE INDEX IX_CashClosings_ClosedAt ON dbo.CashClosings(ClosedAt DESC);
    CREATE INDEX IX_AuditLogs_EntityTime ON dbo.AuditLogs(EntityName, EntityKey, OccurredAt DESC);
    CREATE INDEX IX_AuditLogs_UserTime ON dbo.AuditLogs(UserId, OccurredAt DESC);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
