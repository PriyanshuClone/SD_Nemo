BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[TDSStandardDeductions] (
    [TDSStandardDeductionID] uniqueidentifier NOT NULL,
    [StandardDeductionAmount] decimal(18,2) NULL,
    [EffectiveDate] datetime2 NULL,
    [Status] int NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_TDSStandardDeductions] PRIMARY KEY ([TDSStandardDeductionID])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251106044443_tblTDSStandardDeduction', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[TDSSlabsSettings] (
    [TDSSlabsSettingID] uniqueidentifier NOT NULL,
    [MinAmount] decimal(18,2) NULL,
    [MaxAmount] decimal(18,2) NULL,
    [Rate] decimal(18,2) NULL,
    [Status] int NULL,
    [TDSStandardDeductionID] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_TDSSlabsSettings] PRIMARY KEY ([TDSSlabsSettingID]),
    CONSTRAINT [FK_TDSSlabsSettings_TDSStandardDeductions_TDSStandardDeductionID] FOREIGN KEY ([TDSStandardDeductionID]) REFERENCES [dbo].[TDSStandardDeductions] ([TDSStandardDeductionID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_TDSSlabsSettings_TDSStandardDeductionID] ON [dbo].[TDSSlabsSettings] ([TDSStandardDeductionID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251107045931_tbltdsslabsetting', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeTDSHeaders] (
    [EmployeeTDSHeaderID] uniqueidentifier NOT NULL,
    [EmployeeID] uniqueidentifier NOT NULL,
    [FromDate] datetime2 NOT NULL,
    [ToDate] datetime2 NOT NULL,
    [MonthlySalary] decimal(18,2) NOT NULL,
    [AnnualSalary] decimal(18,2) NOT NULL,
    [ActualAnnualEarning] decimal(18,2) NOT NULL,
    [TaxableIncome] decimal(18,2) NOT NULL,
    [TotalTax] decimal(18,2) NOT NULL,
    [MonthlyTax] decimal(18,2) NOT NULL,
    [Status] int NOT NULL,
    [UtilityFinancialYearId] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeTDSHeaders] PRIMARY KEY ([EmployeeTDSHeaderID]),
    CONSTRAINT [FK_EmployeeTDSHeaders_EmployeeBasicDetailes_EmployeeID] FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EmployeeTDSHeaders_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_EmployeeTDSHeaders_EmployeeID] ON [dbo].[EmployeeTDSHeaders] ([EmployeeID]);
GO

CREATE INDEX [IX_EmployeeTDSHeaders_UtilityFinancialYearId] ON [dbo].[EmployeeTDSHeaders] ([UtilityFinancialYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251110055734_tblEmployeeTDSHeader', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeTDSSchedules] (
    [EmployeeTDSScheduleID] uniqueidentifier NOT NULL,
    [EmployeeTDSHeaderID] uniqueidentifier NOT NULL,
    [MonthAndYear] datetime2 NOT NULL,
    [ToDate] datetime2 NOT NULL,
    [MonthlyIncome] decimal(18,2) NOT NULL,
    [TaxDeduction] decimal(18,2) NOT NULL,
    [TDSStatus] nvarchar(max) NOT NULL,
    [Revised] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeTDSSchedules] PRIMARY KEY ([EmployeeTDSScheduleID]),
    CONSTRAINT [FK_EmployeeTDSSchedules_EmployeeTDSHeaders_EmployeeTDSHeaderID] FOREIGN KEY ([EmployeeTDSHeaderID]) REFERENCES [dbo].[EmployeeTDSHeaders] ([EmployeeTDSHeaderID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_EmployeeTDSSchedules_EmployeeTDSHeaderID] ON [dbo].[EmployeeTDSSchedules] ([EmployeeTDSHeaderID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251110061429_tblEmployeeTDSSchedule', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeTDSSchedules]') AND [c].[name] = N'ToDate');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeTDSSchedules] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [dbo].[EmployeeTDSSchedules] DROP COLUMN [ToDate];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251110091921_RemovecolumnfromEMployeeTDSSchedule', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeTDSSchedules]') AND [c].[name] = N'TaxDeduction');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeTDSSchedules] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [dbo].[EmployeeTDSSchedules] ALTER COLUMN [TaxDeduction] decimal(18,2) NULL;
GO

CREATE TABLE [dbo].[ESICalculationMonthLimits] (
    [ESICalculationMonthLimitID] uniqueidentifier NOT NULL,
    [BranchID] uniqueidentifier NOT NULL,
    [FirstMonth] nvarchar(max) NOT NULL,
    [SecondMonth] nvarchar(max) NOT NULL,
    [Status] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ESICalculationMonthLimits] PRIMARY KEY ([ESICalculationMonthLimitID]),
    CONSTRAINT [FK_ESICalculationMonthLimits_CompanyBranches_BranchID] FOREIGN KEY ([BranchID]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_ESICalculationMonthLimits_BranchID] ON [dbo].[ESICalculationMonthLimits] ([BranchID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251112081301_tblESICalculationMonthLimit', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AttendencePolicies] ADD [Status] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251115055719_AddedStatusInAttendancePolicy', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('929e181f-7cb1-833c-9c0e-4910570765da', N'ESI Rule', N'ESIRule', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/esiCalculationMonthLimit', N'Testing', 115, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('86488b66-6c5b-46fe-f2d3-08dd49ca0c69', '929e181f-7cb1-433c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('86488b66-7c5b-46fe-f2d3-08dd49ca0c69', '929e181f-7cb1-433c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('20488b66-6c5b-46fe-f2d3-08dd49ca0c68', '929e181f-7cb1-833c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('20488b66-6c5b-46fe-f2d3-08dd49ca0c69', '929e181f-7cb1-833c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251121071042_AddedESIRuleMenu', N'6.0.20');
GO

COMMIT;
GO

