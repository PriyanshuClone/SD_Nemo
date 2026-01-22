-- Performance Optimization for GetAllLeavesDetails API
-- This script adds an index on CreatedDate column to improve ORDER BY performance

-- Add index on CreatedDate for better sorting performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_EmployeeleaveDetails_CreatedDate' AND object_id = OBJECT_ID('dbo.EmployeeleaveDetails'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_EmployeeleaveDetails_CreatedDate
    ON dbo.EmployeeleaveDetails (CreatedDate DESC)
    INCLUDE (EmployeeId, LeaveYearId, LeaveTypeMasterId, TotalEntitlement, TotalEcumulated, Availed, TotalAvailable, TotalApplied, ModifiedDate);
    
    PRINT 'Index IX_EmployeeleaveDetails_CreatedDate created successfully';
END
ELSE
BEGIN
    PRINT 'Index IX_EmployeeleaveDetails_CreatedDate already exists';
END
GO

-- Optional: Update statistics to ensure query optimizer uses the best execution plan
UPDATE STATISTICS dbo.EmployeeleaveDetails;
GO

PRINT 'Database optimization completed successfully';
