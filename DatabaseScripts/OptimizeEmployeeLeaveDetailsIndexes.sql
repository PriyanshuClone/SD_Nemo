-- Performance Optimization for GetAllLeavesDetails API
-- This script adds comprehensive indexes to improve query performance

-- Index on CreatedDate for ORDER BY performance (already exists but included for completeness)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_EmployeeleaveDetails_CreatedDate' AND object_id = OBJECT_ID('dbo.EmployeeleaveDetails'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_EmployeeleaveDetails_CreatedDate
    ON dbo.EmployeeleaveDetails (CreatedDate DESC)
    INCLUDE (EmployeeId, LeaveYearId, LeaveTypeMasterId, TotalEntitlement, TotalEcumulated, Availed, TotalAvailable, TotalApplied, ModifiedDate);
    
    PRINT 'Index IX_EmployeeleaveDetails_CreatedDate created successfully';
END

-- Index on EmployeeId for JOIN performance with EmployeeBasicDetail
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_EmployeeleaveDetails_EmployeeId' AND object_id = OBJECT_ID('dbo.EmployeeleaveDetails'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_EmployeeleaveDetails_EmployeeId
    ON dbo.EmployeeleaveDetails (EmployeeId)
    INCLUDE (LeaveYearId, LeaveTypeMasterId, TotalEntitlement, TotalEcumulated, Availed, TotalAvailable, TotalApplied, CreatedDate, ModifiedDate);
    
    PRINT 'Index IX_EmployeeleaveDetails_EmployeeId created successfully';
END

-- Index on LeaveYearId for JOIN performance with LeaveYear
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_EmployeeleaveDetails_LeaveYearId' AND object_id = OBJECT_ID('dbo.EmployeeleaveDetails'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_EmployeeleaveDetails_LeaveYearId
    ON dbo.EmployeeleaveDetails (LeaveYearId)
    INCLUDE (EmployeeId, LeaveTypeMasterId, TotalEntitlement, TotalEcumulated, Availed, TotalAvailable, TotalApplied, CreatedDate, ModifiedDate);
    
    PRINT 'Index IX_EmployeeleaveDetails_LeaveYearId created successfully';
END

-- Index on LeaveTypeMasterId for JOIN performance with LeaveTypeMaster
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_EmployeeleaveDetails_LeaveTypeMasterId' AND object_id = OBJECT_ID('dbo.EmployeeleaveDetails'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_EmployeeleaveDetails_LeaveTypeMasterId
    ON dbo.EmployeeleaveDetails (LeaveTypeMasterId)
    INCLUDE (EmployeeId, LeaveYearId, TotalEntitlement, TotalEcumulated, Availed, TotalAvailable, TotalApplied, CreatedDate, ModifiedDate);
    
    PRINT 'Index IX_EmployeeleaveDetails_LeaveTypeMasterId created successfully';
END

-- Composite index for common query patterns
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_EmployeeleaveDetails_Composite' AND object_id = OBJECT_ID('dbo.EmployeeleaveDetails'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_EmployeeleaveDetails_Composite
    ON dbo.EmployeeleaveDetails (CreatedDate DESC, EmployeeId)
    INCLUDE (LeaveYearId, LeaveTypeMasterId, TotalEntitlement, TotalEcumulated, Availed, TotalAvailable, TotalApplied, ModifiedDate);
    
    PRINT 'Index IX_EmployeeleaveDetails_Composite created successfully';
END

-- Ensure EmployeeBasicDetail has index on primary key (should exist but verify)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'PK_EmployeeBasicDetail' AND object_id = OBJECT_ID('dbo.EmployeeBasicDetail'))
BEGIN
    ALTER TABLE dbo.EmployeeBasicDetail ADD CONSTRAINT PK_EmployeeBasicDetail PRIMARY KEY (EmployeeId);
    PRINT 'Primary key constraint added to EmployeeBasicDetail';
END

-- Ensure LeaveYear has index on primary key
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'PK_LeaveYear' AND object_id = OBJECT_ID('dbo.LeaveYear'))
BEGIN
    ALTER TABLE dbo.LeaveYear ADD CONSTRAINT PK_LeaveYear PRIMARY KEY (LeaveYearId);
    PRINT 'Primary key constraint added to LeaveYear';
END

-- Ensure LeaveTypeMaster has index on primary key
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'PK_LeaveTypeMaster' AND object_id = OBJECT_ID('dbo.LeaveTypeMaster'))
BEGIN
    ALTER TABLE dbo.LeaveTypeMaster ADD CONSTRAINT PK_LeaveTypeMaster PRIMARY KEY (LeaveTypeMasterId);
    PRINT 'Primary key constraint added to LeaveTypeMaster';
END

-- Update statistics to ensure query optimizer uses the best execution plan
UPDATE STATISTICS dbo.EmployeeleaveDetails;
UPDATE STATISTICS dbo.EmployeeBasicDetail;
UPDATE STATISTICS dbo.LeaveYear;
UPDATE STATISTICS dbo.LeaveTypeMaster;

PRINT 'Database optimization completed successfully';
