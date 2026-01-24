SET NOCOUNT ON;
DECLARE @sql NVARCHAR(MAX) = '';

PRINT 'Starting Index Optimization for Employee List APIs...';

-- Loop through schemas
SELECT @sql = @sql + 
    'IF SCHEMA_ID(''' + s.name + ''') IS NOT NULL
    BEGIN
        PRINT ''Processing Schema: ' + s.name + ''';

        -- 1. AddressDetailes (Joined in Employee Details)
        IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas ts ON t.schema_id = ts.schema_id WHERE ts.name = ''' + s.name + ''' AND t.name = ''AddressDetailes'')
        BEGIN
             IF EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = OBJECT_ID(''' + QUOTENAME(s.name) + '.[AddressDetailes]'') AND i.name = ''IX_AddressDetailes_EmployeeId'')
                 DROP INDEX [IX_AddressDetailes_EmployeeId] ON ' + QUOTENAME(s.name) + '.[AddressDetailes];

             CREATE NONCLUSTERED INDEX [IX_AddressDetailes_EmployeeId]
             ON ' + QUOTENAME(s.name) + '.[AddressDetailes] ([EmployeeId])
             INCLUDE ([AddressType], [CityId], [StateId], [CountryId], [PinCode]);
             
             PRINT ''  + Created IX_AddressDetailes_EmployeeId'';
        END

        -- 2. EmployeeBankDetailes (Inconsistent Naming - es suffix)
        IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas ts ON t.schema_id = ts.schema_id WHERE ts.name = ''' + s.name + ''' AND t.name = ''EmployeeBankDetailes'')
        BEGIN
             IF EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = OBJECT_ID(''' + QUOTENAME(s.name) + '.[EmployeeBankDetailes]'') AND i.name = ''IX_EmployeeBankDetailes_EmployeeId'')
                 DROP INDEX [IX_EmployeeBankDetailes_EmployeeId] ON ' + QUOTENAME(s.name) + '.[EmployeeBankDetailes];

             CREATE NONCLUSTERED INDEX [IX_EmployeeBankDetailes_EmployeeId]
             ON ' + QUOTENAME(s.name) + '.[EmployeeBankDetailes] ([EmployeeId]);
             
             PRINT ''  + Created IX_EmployeeBankDetailes_EmployeeId'';
        END

        -- 3. EmployeeContactDetailes (Inconsistent Naming - es suffix)
        IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas ts ON t.schema_id = ts.schema_id WHERE ts.name = ''' + s.name + ''' AND t.name = ''EmployeeContactDetailes'')
        BEGIN
             IF EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = OBJECT_ID(''' + QUOTENAME(s.name) + '.[EmployeeContactDetailes]'') AND i.name = ''IX_EmployeeContactDetailes_EmployeeId'')
                 DROP INDEX [IX_EmployeeContactDetailes_EmployeeId] ON ' + QUOTENAME(s.name) + '.[EmployeeContactDetailes];

             CREATE NONCLUSTERED INDEX [IX_EmployeeContactDetailes_EmployeeId]
             ON ' + QUOTENAME(s.name) + '.[EmployeeContactDetailes] ([EmployeeId]);
             
             PRINT ''  + Created IX_EmployeeContactDetailes_EmployeeId'';
        END

        -- 4. EmployeeEducationDetails (Standard Plural)
        IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas ts ON t.schema_id = ts.schema_id WHERE ts.name = ''' + s.name + ''' AND t.name = ''EmployeeEducationDetails'')
        BEGIN
             IF EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = OBJECT_ID(''' + QUOTENAME(s.name) + '.[EmployeeEducationDetails]'') AND i.name = ''IX_EmployeeEducationDetails_EmployeeId'')
                 DROP INDEX [IX_EmployeeEducationDetails_EmployeeId] ON ' + QUOTENAME(s.name) + '.[EmployeeEducationDetails];

             CREATE NONCLUSTERED INDEX [IX_EmployeeEducationDetails_EmployeeId]
             ON ' + QUOTENAME(s.name) + '.[EmployeeEducationDetails] ([EmployeeId]);
             
             PRINT ''  + Created IX_EmployeeEducationDetails_EmployeeId'';
        END

        -- 5. EmployeeFamilyDetailes (Inconsistent Naming - es suffix)
        IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas ts ON t.schema_id = ts.schema_id WHERE ts.name = ''' + s.name + ''' AND t.name = ''EmployeeFamilyDetailes'')
        BEGIN
             IF EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = OBJECT_ID(''' + QUOTENAME(s.name) + '.[EmployeeFamilyDetailes]'') AND i.name = ''IX_EmployeeFamilyDetailes_EmployeeId'')
                 DROP INDEX [IX_EmployeeFamilyDetailes_EmployeeId] ON ' + QUOTENAME(s.name) + '.[EmployeeFamilyDetailes];

             CREATE NONCLUSTERED INDEX [IX_EmployeeFamilyDetailes_EmployeeId]
             ON ' + QUOTENAME(s.name) + '.[EmployeeFamilyDetailes] ([EmployeeId]);
             
             PRINT ''  + Created IX_EmployeeFamilyDetailes_EmployeeId'';
        END

        -- 6. EmployeePersonalDetails (Standard Plural) - Critical for the Personal Details List Join
        IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas ts ON t.schema_id = ts.schema_id WHERE ts.name = ''' + s.name + ''' AND t.name = ''EmployeePersonalDetails'')
        BEGIN
             IF EXISTS (SELECT 1 FROM sys.indexes i WHERE i.object_id = OBJECT_ID(''' + QUOTENAME(s.name) + '.[EmployeePersonalDetails]'') AND i.name = ''IX_EmployeePersonalDetails_EmployeeId'')
                 DROP INDEX [IX_EmployeePersonalDetails_EmployeeId] ON ' + QUOTENAME(s.name) + '.[EmployeePersonalDetails];

             CREATE NONCLUSTERED INDEX [IX_EmployeePersonalDetails_EmployeeId]
             ON ' + QUOTENAME(s.name) + '.[EmployeePersonalDetails] ([EmployeeId]);
             
             PRINT ''  + Created IX_EmployeePersonalDetails_EmployeeId'';
        END

    END' + CHAR(13) + CHAR(10)
FROM sys.schemas s
WHERE s.name NOT IN ('sys', 'INFORMATION_SCHEMA');

-- Execute the dynamic SQL
EXEC sp_executesql @sql;

PRINT '=== Employee List Optimization Completed ===';
GO
