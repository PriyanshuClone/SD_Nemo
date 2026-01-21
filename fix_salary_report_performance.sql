SET NOCOUNT ON;
DECLARE @sql NVARCHAR(MAX) = '';

PRINT 'Starting MASTER Index Optimization...';
PRINT 'This script targets ALL 5 performance bottlenecks identified in the Salary Report.';

-- Loop through all schemas to find tables and apply indexes
SELECT @sql = @sql + 
    'IF SCHEMA_ID(''' + s.name + ''') IS NOT NULL
    BEGIN
        PRINT ''Processing Schema: ' + s.name + ''';

        -- 1. EmployeeStatutoryIdentityNos (The 4-minute killer)
        -- Fixes subqueries for PF/ESI/UAN/PAN
        IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas ts ON t.schema_id = ts.schema_id WHERE ts.name = ''' + s.name + ''' AND t.name = ''EmployeeStatutoryIdentityNos'')
        BEGIN
             IF EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = OBJECT_ID(''' + QUOTENAME(s.name) + '.[EmployeeStatutoryIdentityNos]'') AND i.name = ''IX_EmployeeStatutoryIdentityNos_EmployeeId'')
                 DROP INDEX [IX_EmployeeStatutoryIdentityNos_EmployeeId] ON ' + QUOTENAME(s.name) + '.[EmployeeStatutoryIdentityNos];

             CREATE NONCLUSTERED INDEX [IX_EmployeeStatutoryIdentityNos_EmployeeId]
             ON ' + QUOTENAME(s.name) + '.[EmployeeStatutoryIdentityNos] ([EmployeeId])
             INCLUDE ([EmployeePfno], [EmployeeEsino], [EmployeeUanno], [EmployeePanno]);
             
             PRINT ''  + Created IX_EmployeeStatutoryIdentityNos_EmployeeId'';
        END

        -- 2. EmployeeleaveDetails (The 30-second lag)
        -- Fixes leave balance collection fetch
        IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas ts ON t.schema_id = ts.schema_id WHERE ts.name = ''' + s.name + ''' AND t.name = ''EmployeeleaveDetails'')
        BEGIN
             IF EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = OBJECT_ID(''' + QUOTENAME(s.name) + '.[EmployeeleaveDetails]'') AND i.name = ''IX_EmployeeleaveDetails_EmployeeId'')
                 DROP INDEX [IX_EmployeeleaveDetails_EmployeeId] ON ' + QUOTENAME(s.name) + '.[EmployeeleaveDetails];

             CREATE NONCLUSTERED INDEX [IX_EmployeeleaveDetails_EmployeeId]
             ON ' + QUOTENAME(s.name) + '.[EmployeeleaveDetails] ([EmployeeId])
             INCLUDE ([LeaveTypeMasterId], [TotalEntitlement], [TotalEcumulated], [Availed], [TotalAvailable], [TotalApplied]);
             
             PRINT ''  + Created IX_EmployeeleaveDetails_EmployeeId'';
        END

        -- 3. SalaryDetails (The Volume Heavyweight)
        -- Prevents scanning millions of rows to find salary components
        IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas ts ON t.schema_id = ts.schema_id WHERE ts.name = ''' + s.name + ''' AND t.name = ''SalaryDetails'')
        BEGIN
             IF EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = OBJECT_ID(''' + QUOTENAME(s.name) + '.[SalaryDetails]'') AND i.name = ''IX_SalaryDetails_SalaryID_Includes'')
                 DROP INDEX [IX_SalaryDetails_SalaryID_Includes] ON ' + QUOTENAME(s.name) + '.[SalaryDetails];

             CREATE NONCLUSTERED INDEX [IX_SalaryDetails_SalaryID_Includes]
             ON ' + QUOTENAME(s.name) + '.[SalaryDetails] ([SalaryID])
             INCLUDE ([Amount], [PayHeadId]);
             
             PRINT ''  + Created IX_SalaryDetails_SalaryID_Includes'';
        END

        -- 4. SalaryLoanRecoveries (Loan Lookup)
        IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas ts ON t.schema_id = ts.schema_id WHERE ts.name = ''' + s.name + ''' AND t.name = ''SalaryLoanRecoveries'')
        BEGIN
             IF EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = OBJECT_ID(''' + QUOTENAME(s.name) + '.[SalaryLoanRecoveries]'') AND i.name = ''IX_SalaryLoanRecoveries_SalaryID_Includes'')
                 DROP INDEX [IX_SalaryLoanRecoveries_SalaryID_Includes] ON ' + QUOTENAME(s.name) + '.[SalaryLoanRecoveries];

             CREATE NONCLUSTERED INDEX [IX_SalaryLoanRecoveries_SalaryID_Includes]
             ON ' + QUOTENAME(s.name) + '.[SalaryLoanRecoveries] ([SalaryID])
             INCLUDE ([EmployeeLoanRecoveryId]);
             
             PRINT ''  + Created IX_SalaryLoanRecoveries_SalaryID_Includes'';
        END

        -- 5. PayHeads (Metadata Lookup)
        IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas ts ON t.schema_id = ts.schema_id WHERE ts.name = ''' + s.name + ''' AND t.name = ''PayHeads'')
        BEGIN
             IF EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = OBJECT_ID(''' + QUOTENAME(s.name) + '.[PayHeads]'') AND i.name = ''IX_PayHeads_PayHeadGroupId'')
                 DROP INDEX [IX_PayHeads_PayHeadGroupId] ON ' + QUOTENAME(s.name) + '.[PayHeads];

             CREATE NONCLUSTERED INDEX [IX_PayHeads_PayHeadGroupId]
             ON ' + QUOTENAME(s.name) + '.[PayHeads] ([PayHeadGroupId])
             INCLUDE ([PayHeadName], [PayHeadType], [PayHeadDisplayName]);
             
             PRINT ''  + Created IX_PayHeads_PayHeadGroupId'';
        END

    END' + CHAR(13) + CHAR(10)
FROM sys.schemas s
WHERE s.name NOT IN ('sys', 'INFORMATION_SCHEMA')
  AND (EXISTS (SELECT 1 FROM sys.tables t WHERE t.schema_id = s.schema_id AND t.name = 'SalaryDetails'));

-- Execute the dynamic SQL
EXEC sp_executesql @sql;

PRINT '=== Master Optimization Completed ===';
PRINT 'All 5 critical indexes have been applied/refreshed.';
GO
