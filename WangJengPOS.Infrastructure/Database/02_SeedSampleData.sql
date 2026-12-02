/*
    WangJengPOS repeatable sample master data
    Run this script in the same target database after 01_CreateDatabaseTables.sql.

    Inserts use stable business codes and unique constraints; existing rows are not
    deleted or truncated. No user account, password, sale, or cash-shift is seeded.
    Transaction documents require an authenticated actor and are intentionally left
    for application-driven test scenarios. Inventory starts at zero in each warehouse.

    Tax rates, product prices, and promotion dates below are illustrative test data,
    not accounting or tax advice. Confirm local tax treatment before production use.
*/
USE [WangJengPOSDB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
       OR OBJECT_ID(N'dbo.StockBalances', N'U') IS NULL
       OR OBJECT_ID(N'dbo.RolePermissions', N'U') IS NULL
    BEGIN
        ;THROW 51001, 'Run 01_CreateDatabaseTables.sql before seeding sample data.', 1;
    END;

    INSERT dbo.Categories (CategoryCode, CategoryName, Description)
    SELECT v.CategoryCode, v.CategoryName, v.Description
    FROM (VALUES
        (N'BEVERAGE', N'เครื่องดื่ม', N'ตัวอย่างหมวดเครื่องดื่ม'),
        (N'GROCERY', N'ของชำ', N'ตัวอย่างสินค้าอุปโภคบริโภค'),
        (N'SNACK', N'ขนมขบเคี้ยว', N'ตัวอย่างขนมและของทานเล่น'),
        (N'DAIRY', N'ผลิตภัณฑ์นม', N'ตัวอย่างสินค้าแช่เย็น'),
        (N'HOMECARE', N'ของใช้ในบ้าน', N'ตัวอย่างผลิตภัณฑ์ทำความสะอาด'),
        (N'PERSONAL', N'ของใช้ส่วนบุคคล', N'ตัวอย่างสินค้าอุปโภค')
    ) AS v(CategoryCode, CategoryName, Description)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.Categories AS c WHERE c.CategoryCode = v.CategoryCode);

    INSERT dbo.Units (UnitCode, UnitName, UnitNameEnglish, DimensionCode)
    SELECT v.UnitCode, v.UnitName, v.UnitNameEnglish, v.DimensionCode
    FROM (VALUES
        (N'EA', N'ชิ้น', N'Each', N'Count'),
        (N'PK', N'แพ็ก', N'Pack', N'Count'),
        (N'BOX', N'กล่อง', N'Box', N'Count'),
        (N'CTN', N'ลัง', N'Carton', N'Count'),
        (N'BTL', N'ขวด', N'Bottle', N'Volume'),
        (N'KG', N'กิโลกรัม', N'Kilogram', N'Mass'),
        (N'G', N'กรัม', N'Gram', N'Mass'),
        (N'BAG', N'ถุง', N'Bag', N'Count'),
        (N'L', N'ลิตร', N'Liter', N'Volume'),
        (N'ML', N'มิลลิลิตร', N'Milliliter', N'Volume')
    ) AS v(UnitCode, UnitName, UnitNameEnglish, DimensionCode)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.Units AS u WHERE u.UnitCode = v.UnitCode);

    INSERT dbo.TaxRates (TaxCode, TaxName, RatePercent, IsActive, EffectiveFrom)
    SELECT v.TaxCode, v.TaxName, v.RatePercent, 1, CONVERT(DATETIME2(0), '20260101', 112)
    FROM (VALUES
        (N'VAT7-DEMO', N'VAT 7% (sample)', CONVERT(DECIMAL(9,4), 7.0000)),
        (N'VAT0-DEMO', N'VAT 0% (sample)', CONVERT(DECIMAL(9,4), 0.0000))
    ) AS v(TaxCode, TaxName, RatePercent)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.TaxRates AS t WHERE t.TaxCode = v.TaxCode);

    INSERT dbo.Warehouses (WarehouseCode, WarehouseName, Address)
    SELECT v.WarehouseCode, v.WarehouseName, v.Address
    FROM (VALUES
        (N'WH-MAIN', N'คลังหน้าร้าน', N'ที่อยู่ตัวอย่าง - ไม่ใช่สถานที่จริง'),
        (N'WH-BACK', N'คลังสำรอง', N'ที่อยู่ตัวอย่าง - ไม่ใช่สถานที่จริง')
    ) AS v(WarehouseCode, WarehouseName, Address)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.Warehouses AS w WHERE w.WarehouseCode = v.WarehouseCode);

    INSERT dbo.Suppliers (SupplierCode, SupplierName, ContactName, Phone, Email, Address)
    SELECT v.SupplierCode, v.SupplierName, v.ContactName, v.Phone, v.Email, v.Address
    FROM (VALUES
        (N'SUP-DEMO-001', N'บริษัทตัวอย่างค้าส่ง จำกัด', N'ผู้ติดต่อสมมติ', NULL, NULL, N'ที่อยู่สมมติ'),
        (N'SUP-DEMO-002', N'ห้างหุ้นส่วนตัวอย่างซัพพลาย', N'ผู้ติดต่อสมมติ', NULL, NULL, N'ที่อยู่สมมติ')
    ) AS v(SupplierCode, SupplierName, ContactName, Phone, Email, Address)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.Suppliers AS s WHERE s.SupplierCode = v.SupplierCode);

    INSERT dbo.CustomerGroups (GroupCode, GroupName, Description)
    SELECT v.GroupCode, v.GroupName, v.Description
    FROM (VALUES
        (N'RETAIL', N'ลูกค้าทั่วไป', N'กลุ่มลูกค้าทั่วไป'),
        (N'MEMBER', N'สมาชิก', N'กลุ่มสมาชิกตัวอย่าง'),
        (N'WHOLESALE', N'ลูกค้าขายส่ง', N'กลุ่มลูกค้าขายส่งตัวอย่าง')
    ) AS v(GroupCode, GroupName, Description)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.CustomerGroups AS g WHERE g.GroupCode = v.GroupCode);

    INSERT dbo.Customers (CustomerCode, CustomerGroupId, DisplayName, MemberSince)
    SELECT v.CustomerCode, g.CustomerGroupId, v.DisplayName, v.MemberSince
    FROM (VALUES
        (N'CUS-DEMO-001', N'MEMBER', N'ลูกค้าตัวอย่าง 001', CONVERT(DATETIME2(0), '20260101', 112)),
        (N'CUS-DEMO-002', N'RETAIL', N'ลูกค้าตัวอย่าง 002', CONVERT(DATETIME2(0), '20260101', 112))
    ) AS v(CustomerCode, GroupCode, DisplayName, MemberSince)
    INNER JOIN dbo.CustomerGroups AS g ON g.GroupCode = v.GroupCode
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.Customers AS c WHERE c.CustomerCode = v.CustomerCode);

    INSERT dbo.Employees (EmployeeCode, FirstName, LastName, IsActive)
    SELECT v.EmployeeCode, v.FirstName, v.LastName, 1
    FROM (VALUES
        (N'EMP-DEMO-001', N'พนักงาน', N'ตัวอย่างหนึ่ง'),
        (N'EMP-DEMO-002', N'พนักงาน', N'ตัวอย่างสอง'),
        (N'EMP-DEMO-003', N'พนักงาน', N'ตัวอย่างสาม')
    ) AS v(EmployeeCode, FirstName, LastName)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.Employees AS e WHERE e.EmployeeCode = v.EmployeeCode);

    INSERT dbo.Roles (RoleCode, RoleName, Description, IsSystemRole)
    SELECT v.RoleCode, v.RoleName, v.Description, 1
    FROM (VALUES
        (N'POS_ADMIN', N'ผู้ดูแลระบบ POS', N'สิทธิ์จัดการระบบสำหรับกำหนดโดยผู้ดูแล'),
        (N'STORE_MANAGER', N'ผู้จัดการร้าน', N'จัดการงานร้านและดูรายงาน'),
        (N'CASHIER', N'พนักงานขาย', N'ขายสินค้าและจัดการกะที่ได้รับอนุญาต'),
        (N'INVENTORY_STAFF', N'พนักงานคลัง', N'ดูแลสินค้าและงานคลัง'),
        (N'WEB_CATALOG_EDITOR', N'ผู้ดูแลสินค้าเว็บ', N'ดูและแก้ไขข้อมูลสินค้าเบื้องต้นผ่านเว็บ'),
        (N'WEB_STOCK_VIEWER', N'ผู้ดูสต๊อกเว็บ', N'ดูข้อมูลสินค้าและสต๊อกผ่านเว็บเท่านั้น')
    ) AS v(RoleCode, RoleName, Description)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.Roles AS r WHERE r.RoleCode = v.RoleCode);

    INSERT dbo.Permissions (PermissionCode, PermissionName, PermissionGroup, Description)
    SELECT v.PermissionCode, v.PermissionName, v.PermissionGroup, v.Description
    FROM (VALUES
        (N'Product.Read', N'ดูสินค้า', N'Product', N'อ่านข้อมูลสินค้า'),
        (N'Product.EditBasic', N'แก้ไขข้อมูลสินค้าพื้นฐาน', N'Product', N'แก้ไขชื่อ คำอธิบาย และหมวดหมู่สินค้า'),
        (N'Product.ManagePrice', N'จัดการราคาสินค้า', N'Product', N'สร้างและแก้ไขราคาสินค้า'),
        (N'Inventory.Read', N'ดูสต๊อก', N'Inventory', N'อ่านยอดและประวัติสต๊อก'),
        (N'Inventory.Adjust', N'ปรับปรุงสต๊อก', N'Inventory', N'ทำรายการปรับปรุงหรือนับสต๊อก'),
        (N'Inventory.Transfer', N'โอนสต๊อก', N'Inventory', N'โอนสินค้าระหว่างคลัง'),
        (N'Sales.Create', N'บันทึกการขาย', N'Sales', N'สร้างและยืนยันใบขาย'),
        (N'Sales.Return', N'คืนสินค้า', N'Sales', N'ทำรายการคืนสินค้าอ้างอิงใบขาย'),
        (N'Sales.Cancel', N'ยกเลิกการขาย', N'Sales', N'ยกเลิกใบขายพร้อมเหตุผล'),
        (N'Purchasing.Manage', N'จัดการจัดซื้อ', N'Purchasing', N'สร้างใบสั่งซื้อและรับสินค้า'),
        (N'Customers.Manage', N'จัดการลูกค้า', N'Customer', N'ดูแลข้อมูลลูกค้าและสมาชิก'),
        (N'CashShift.Open', N'เปิดกะ', N'Cash', N'เปิดกะเครื่องรับชำระเงิน'),
        (N'CashShift.Close', N'ปิดกะ', N'Cash', N'นับเงินและปิดกะ'),
        (N'Reports.Sales', N'รายงานยอดขาย', N'Reports', N'ดูรายงานยอดขายและกำไร'),
        (N'Reports.Inventory', N'รายงานคลัง', N'Reports', N'ดูรายงานสต๊อกและต้นทุน'),
        (N'Users.Manage', N'จัดการผู้ใช้', N'Authorization', N'จัดการบัญชี บทบาท และสิทธิ์'),
        (N'Web.Product.Read', N'เว็บดูสินค้า', N'Web', N'อ่านข้อมูลสินค้าในเว็บ'),
        (N'Web.Product.EditBasic', N'เว็บแก้ไขสินค้าพื้นฐาน', N'Web', N'แก้ไขข้อมูลสินค้าเบื้องต้นในเว็บ'),
        (N'Web.Inventory.Read', N'เว็บดูสต๊อก', N'Web', N'อ่านยอดสต๊อกในเว็บ')
    ) AS v(PermissionCode, PermissionName, PermissionGroup, Description)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.Permissions AS p WHERE p.PermissionCode = v.PermissionCode);

    /* No Users are seeded: creating an account requires an application-generated password hash. */
    INSERT dbo.RolePermissions (RoleId, PermissionId)
    SELECT r.RoleId, p.PermissionId
    FROM (VALUES
        (N'POS_ADMIN', N'Product.Read'), (N'POS_ADMIN', N'Product.EditBasic'),
        (N'POS_ADMIN', N'Product.ManagePrice'), (N'POS_ADMIN', N'Inventory.Read'),
        (N'POS_ADMIN', N'Inventory.Adjust'), (N'POS_ADMIN', N'Inventory.Transfer'),
        (N'POS_ADMIN', N'Sales.Create'), (N'POS_ADMIN', N'Sales.Return'),
        (N'POS_ADMIN', N'Sales.Cancel'), (N'POS_ADMIN', N'Purchasing.Manage'),
        (N'POS_ADMIN', N'Customers.Manage'), (N'POS_ADMIN', N'CashShift.Open'),
        (N'POS_ADMIN', N'CashShift.Close'), (N'POS_ADMIN', N'Reports.Sales'),
        (N'POS_ADMIN', N'Reports.Inventory'), (N'POS_ADMIN', N'Users.Manage'),
        (N'POS_ADMIN', N'Web.Product.Read'), (N'POS_ADMIN', N'Web.Product.EditBasic'),
        (N'POS_ADMIN', N'Web.Inventory.Read'),
        (N'STORE_MANAGER', N'Product.Read'), (N'STORE_MANAGER', N'Product.EditBasic'),
        (N'STORE_MANAGER', N'Product.ManagePrice'), (N'STORE_MANAGER', N'Inventory.Read'),
        (N'STORE_MANAGER', N'Inventory.Adjust'), (N'STORE_MANAGER', N'Inventory.Transfer'),
        (N'STORE_MANAGER', N'Sales.Create'), (N'STORE_MANAGER', N'Sales.Return'),
        (N'STORE_MANAGER', N'Sales.Cancel'), (N'STORE_MANAGER', N'Purchasing.Manage'),
        (N'STORE_MANAGER', N'Customers.Manage'), (N'STORE_MANAGER', N'CashShift.Open'),
        (N'STORE_MANAGER', N'CashShift.Close'), (N'STORE_MANAGER', N'Reports.Sales'),
        (N'STORE_MANAGER', N'Reports.Inventory'),
        (N'CASHIER', N'Product.Read'), (N'CASHIER', N'Sales.Create'),
        (N'CASHIER', N'Sales.Return'), (N'CASHIER', N'CashShift.Open'),
        (N'CASHIER', N'CashShift.Close'), (N'CASHIER', N'Customers.Manage'),
        (N'INVENTORY_STAFF', N'Product.Read'), (N'INVENTORY_STAFF', N'Product.EditBasic'),
        (N'INVENTORY_STAFF', N'Inventory.Read'), (N'INVENTORY_STAFF', N'Inventory.Adjust'),
        (N'INVENTORY_STAFF', N'Inventory.Transfer'), (N'INVENTORY_STAFF', N'Purchasing.Manage'),
        (N'WEB_CATALOG_EDITOR', N'Product.Read'), (N'WEB_CATALOG_EDITOR', N'Web.Product.Read'),
        (N'WEB_CATALOG_EDITOR', N'Web.Product.EditBasic'),
        (N'WEB_STOCK_VIEWER', N'Product.Read'), (N'WEB_STOCK_VIEWER', N'Inventory.Read'),
        (N'WEB_STOCK_VIEWER', N'Web.Product.Read'), (N'WEB_STOCK_VIEWER', N'Web.Inventory.Read')
    ) AS v(RoleCode, PermissionCode)
    INNER JOIN dbo.Roles AS r ON r.RoleCode = v.RoleCode
    INNER JOIN dbo.Permissions AS p ON p.PermissionCode = v.PermissionCode
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.RolePermissions AS rp
         WHERE rp.RoleId = r.RoleId AND rp.PermissionId = p.PermissionId);

    INSERT dbo.PaymentMethods (PaymentMethodCode, PaymentMethodName, RequiresReference, IsCash)
    SELECT v.PaymentMethodCode, v.PaymentMethodName, v.RequiresReference, v.IsCash
    FROM (VALUES
        (N'CASH', N'เงินสด', CONVERT(BIT, 0), CONVERT(BIT, 1)),
        (N'BANK_TRANSFER', N'โอนเงินผ่านธนาคาร', CONVERT(BIT, 1), CONVERT(BIT, 0)),
        (N'QR_PAYMENT', N'ชำระผ่าน QR', CONVERT(BIT, 1), CONVERT(BIT, 0)),
        (N'CREDIT_CARD', N'บัตรเครดิต/เดบิต', CONVERT(BIT, 1), CONVERT(BIT, 0))
    ) AS v(PaymentMethodCode, PaymentMethodName, RequiresReference, IsCash)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.PaymentMethods AS p WHERE p.PaymentMethodCode = v.PaymentMethodCode);

    INSERT dbo.CashRegisters (RegisterCode, RegisterName, LocationDescription)
    SELECT N'POS-01', N'เครื่องคิดเงิน 01', N'จุดขายตัวอย่าง'
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.CashRegisters WHERE RegisterCode = N'POS-01');

    INSERT dbo.Products
        (SKU, ProductName, Description, CategoryId, StockUnitId, PurchaseUnitId, SalesUnitId,
         DefaultTaxRateId, IsTaxInclusiveDefault, ReorderLevelBase)
    SELECT v.SKU, v.ProductName, v.Description, c.CategoryId, us.UnitId, up.UnitId, uv.UnitId,
           tr.TaxRateId, 1, v.ReorderLevelBase
    FROM (VALUES
        (N'WJ-WATER-600', N'น้ำดื่ม 600 มล.', N'ตัวอย่างสินค้า ขายเป็นขวด รับซื้อเป็นลัง', N'BEVERAGE', N'BTL', N'CTN', N'BTL', N'VAT7-DEMO', CONVERT(DECIMAL(19,4), 24)),
        (N'WJ-NOODLE-60', N'บะหมี่กึ่งสำเร็จรูป 60 กรัม', N'ตัวอย่างสินค้า ขายเป็นชิ้น รับซื้อเป็นกล่อง', N'GROCERY', N'EA', N'BOX', N'EA', N'VAT7-DEMO', CONVERT(DECIMAL(19,4), 30)),
        (N'WJ-RICE-5KG', N'ข้าวสาร 5 กก.', N'ตัวอย่างสินค้า สต๊อกเป็นกิโลกรัม ขายและซื้อเป็นถุง', N'GROCERY', N'KG', N'BAG', N'BAG', N'VAT0-DEMO', CONVERT(DECIMAL(19,4), 20)),
        (N'WJ-MILK-1L', N'นม UHT 1 ลิตร', N'ตัวอย่างสินค้า ขายเป็นกล่อง รับซื้อเป็นลัง', N'DAIRY', N'BTL', N'CTN', N'BTL', N'VAT7-DEMO', CONVERT(DECIMAL(19,4), 12)),
        (N'WJ-CLEAN-800', N'น้ำยาทำความสะอาด 800 มล.', N'ตัวอย่างสินค้า ขายเป็นขวด รับซื้อเป็นลัง', N'HOMECARE', N'BTL', N'CTN', N'BTL', N'VAT7-DEMO', CONVERT(DECIMAL(19,4), 6)),
        (N'WJ-SNACK-50', N'ขนมขบเคี้ยว 50 กรัม', N'ตัวอย่างสินค้า ขายเป็นแพ็ก รับซื้อเป็นกล่อง', N'SNACK', N'PK', N'BOX', N'PK', N'VAT7-DEMO', CONVERT(DECIMAL(19,4), 24))
    ) AS v(SKU, ProductName, Description, CategoryCode, StockUnitCode, PurchaseUnitCode, SalesUnitCode, TaxCode, ReorderLevelBase)
    INNER JOIN dbo.Categories AS c ON c.CategoryCode = v.CategoryCode
    INNER JOIN dbo.Units AS us ON us.UnitCode = v.StockUnitCode
    INNER JOIN dbo.Units AS up ON up.UnitCode = v.PurchaseUnitCode
    INNER JOIN dbo.Units AS uv ON uv.UnitCode = v.SalesUnitCode
    INNER JOIN dbo.TaxRates AS tr ON tr.TaxCode = v.TaxCode
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.Products AS p WHERE p.SKU = v.SKU);

    INSERT dbo.ProductBarcodes (ProductId, UnitId, BarcodeValue, BarcodeType, IsPrimary)
    SELECT p.ProductId, u.UnitId, v.BarcodeValue, N'Code128', v.IsPrimary
    FROM (VALUES
        (N'WJ-WATER-600', N'BTL', N'WJ-DEMO-WATER600-UNIT', CONVERT(BIT, 1)),
        (N'WJ-WATER-600', N'CTN', N'WJ-DEMO-WATER600-CARTON', CONVERT(BIT, 0)),
        (N'WJ-NOODLE-60', N'EA', N'WJ-DEMO-NOODLE60-UNIT', CONVERT(BIT, 1)),
        (N'WJ-RICE-5KG', N'BAG', N'WJ-DEMO-RICE5KG-BAG', CONVERT(BIT, 1)),
        (N'WJ-MILK-1L', N'BTL', N'WJ-DEMO-MILK1L-UNIT', CONVERT(BIT, 1)),
        (N'WJ-CLEAN-800', N'BTL', N'WJ-DEMO-CLEAN800-UNIT', CONVERT(BIT, 1)),
        (N'WJ-SNACK-50', N'PK', N'WJ-DEMO-SNACK50-PACK', CONVERT(BIT, 1)),
        (N'WJ-SNACK-50', N'BOX', N'WJ-DEMO-SNACK50-BOX', CONVERT(BIT, 0))
    ) AS v(SKU, UnitCode, BarcodeValue, IsPrimary)
    INNER JOIN dbo.Products AS p ON p.SKU = v.SKU
    INNER JOIN dbo.Units AS u ON u.UnitCode = v.UnitCode
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.ProductBarcodes AS b WHERE b.BarcodeValue = v.BarcodeValue);

    INSERT dbo.ProductUnitConversions
        (ProductId, UnitId, ConversionToBase, IsDefaultPurchaseUnit, IsDefaultSalesUnit)
    SELECT p.ProductId, u.UnitId, v.ConversionToBase, v.IsDefaultPurchaseUnit, v.IsDefaultSalesUnit
    FROM (VALUES
        (N'WJ-WATER-600', N'BTL', CONVERT(DECIMAL(19,6), 1), CONVERT(BIT, 0), CONVERT(BIT, 1)),
        (N'WJ-WATER-600', N'CTN', CONVERT(DECIMAL(19,6), 12), CONVERT(BIT, 1), CONVERT(BIT, 0)),
        (N'WJ-NOODLE-60', N'EA', CONVERT(DECIMAL(19,6), 1), CONVERT(BIT, 0), CONVERT(BIT, 1)),
        (N'WJ-NOODLE-60', N'BOX', CONVERT(DECIMAL(19,6), 30), CONVERT(BIT, 1), CONVERT(BIT, 0)),
        (N'WJ-RICE-5KG', N'KG', CONVERT(DECIMAL(19,6), 1), CONVERT(BIT, 0), CONVERT(BIT, 0)),
        (N'WJ-RICE-5KG', N'BAG', CONVERT(DECIMAL(19,6), 5), CONVERT(BIT, 1), CONVERT(BIT, 1)),
        (N'WJ-MILK-1L', N'BTL', CONVERT(DECIMAL(19,6), 1), CONVERT(BIT, 0), CONVERT(BIT, 1)),
        (N'WJ-MILK-1L', N'CTN', CONVERT(DECIMAL(19,6), 12), CONVERT(BIT, 1), CONVERT(BIT, 0)),
        (N'WJ-CLEAN-800', N'BTL', CONVERT(DECIMAL(19,6), 1), CONVERT(BIT, 0), CONVERT(BIT, 1)),
        (N'WJ-CLEAN-800', N'CTN', CONVERT(DECIMAL(19,6), 6), CONVERT(BIT, 1), CONVERT(BIT, 0)),
        (N'WJ-SNACK-50', N'PK', CONVERT(DECIMAL(19,6), 1), CONVERT(BIT, 0), CONVERT(BIT, 1)),
        (N'WJ-SNACK-50', N'BOX', CONVERT(DECIMAL(19,6), 24), CONVERT(BIT, 1), CONVERT(BIT, 0))
    ) AS v(SKU, UnitCode, ConversionToBase, IsDefaultPurchaseUnit, IsDefaultSalesUnit)
    INNER JOIN dbo.Products AS p ON p.SKU = v.SKU
    INNER JOIN dbo.Units AS u ON u.UnitCode = v.UnitCode
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.ProductUnitConversions AS x
         WHERE x.ProductId = p.ProductId AND x.UnitId = u.UnitId);

    INSERT dbo.ProductPrices
        (ProductId, UnitId, UnitPrice, CurrencyCode, IsTaxInclusive, EffectiveFrom)
    SELECT p.ProductId, u.UnitId, v.UnitPrice, 'THB', 1, CONVERT(DATETIME2(0), '20260101', 112)
    FROM (VALUES
        (N'WJ-WATER-600', N'BTL', CONVERT(DECIMAL(19,4), 7.00)),
        (N'WJ-NOODLE-60', N'EA', CONVERT(DECIMAL(19,4), 7.00)),
        (N'WJ-RICE-5KG', N'BAG', CONVERT(DECIMAL(19,4), 195.00)),
        (N'WJ-MILK-1L', N'BTL', CONVERT(DECIMAL(19,4), 22.00)),
        (N'WJ-CLEAN-800', N'BTL', CONVERT(DECIMAL(19,4), 89.00)),
        (N'WJ-SNACK-50', N'PK', CONVERT(DECIMAL(19,4), 10.00))
    ) AS v(SKU, UnitCode, UnitPrice)
    INNER JOIN dbo.Products AS p ON p.SKU = v.SKU
    INNER JOIN dbo.Units AS u ON u.UnitCode = v.UnitCode
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.ProductPrices AS pp
         WHERE pp.ProductId = p.ProductId AND pp.UnitId = u.UnitId
           AND pp.EffectiveFrom = CONVERT(DATETIME2(0), '20260101', 112));

    INSERT dbo.Promotions
        (PromotionCode, PromotionName, Description, DiscountType, DiscountValue,
         MinimumSubtotal, MaximumDiscount, StartsAt, EndsAt, IsActive)
    SELECT N'PROMO-DEMO-SNACK-5', N'ส่วนลดขนมตัวอย่าง 5%', N'ข้อมูลโปรโมชั่นสำหรับทดสอบเท่านั้น',
           N'Percent', 5.0000, 0, 50.00,
           CONVERT(DATETIME2(0), '20260101', 112), CONVERT(DATETIME2(0), '20301231', 112), 1
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.Promotions WHERE PromotionCode = N'PROMO-DEMO-SNACK-5');

    INSERT dbo.PromotionCategories (PromotionId, CategoryId)
    SELECT p.PromotionId, c.CategoryId
    FROM dbo.Promotions AS p
    CROSS JOIN dbo.Categories AS c
    WHERE p.PromotionCode = N'PROMO-DEMO-SNACK-5'
      AND c.CategoryCode = N'SNACK'
      AND NOT EXISTS
        (SELECT 1 FROM dbo.PromotionCategories AS pc
         WHERE pc.PromotionId = p.PromotionId AND pc.CategoryId = c.CategoryId);

    /* Create zero balances for every demo product/warehouse pair; no stock is fabricated. */
    INSERT dbo.StockBalances (ProductId, WarehouseId, QuantityOnHandBase, ReservedQuantityBase, AverageUnitCost, InventoryValue)
    SELECT p.ProductId, w.WarehouseId, 0, 0, 0, 0
    FROM dbo.Products AS p
    CROSS JOIN dbo.Warehouses AS w
    WHERE p.SKU LIKE N'WJ-%'
      AND w.WarehouseCode IN (N'WH-MAIN', N'WH-BACK')
      AND NOT EXISTS
        (SELECT 1 FROM dbo.StockBalances AS b
         WHERE b.ProductId = p.ProductId AND b.WarehouseId = w.WarehouseId);

    INSERT dbo.SystemSettings (SettingKey, SettingValue, ValueType, Description)
    SELECT v.SettingKey, v.SettingValue, v.ValueType, v.Description
    FROM (VALUES
        (N'System.CurrencyCode', N'THB', N'String', N'สกุลเงินตัวอย่างสำหรับร้านค้า'),
        (N'System.TimeZone', N'Asia/Bangkok', N'String', N'เขตเวลาสำหรับแสดงผล; เก็บเวลาในฐานข้อมูลเป็น UTC'),
        (N'Inventory.CostingMethod', N'MovingWeightedAverage', N'String', N'วิธีคำนวณต้นทุนสินค้า'),
        (N'Inventory.AllowNegativeStock', N'false', N'Boolean', N'ห้ามขายจนยอดสต๊อกติดลบ'),
        (N'Sales.MoneyScale', N'2', N'Integer', N'จำนวนตำแหน่งทศนิยมของยอดเงิน')
    ) AS v(SettingKey, SettingValue, ValueType, Description)
    WHERE NOT EXISTS
        (SELECT 1 FROM dbo.SystemSettings AS s WHERE s.SettingKey = v.SettingKey);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
