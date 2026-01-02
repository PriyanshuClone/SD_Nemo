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

BEGIN TRANSACTION;
GO

DROP INDEX [IX_PayHeadGroups_PayHeadGroupName] ON [dbo].[PayHeadGroups];
GO

DROP INDEX [IX_PayHeadGroupMappings_PayHeadGroupId] ON [dbo].[PayHeadGroupMappings];
GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc8';
SELECT @@ROWCOUNT;

GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadGroups]') AND [c].[name] = N'PayHeadGroupName');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadGroups] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [dbo].[PayHeadGroups] ALTER COLUMN [PayHeadGroupName] nvarchar(max) NOT NULL;
GO

CREATE TABLE [dbo].[SalarySummaries] (
    [SalarySummaryId] uniqueidentifier NOT NULL,
    [Month] nvarchar(max) NOT NULL,
    [SalaryYear] nvarchar(max) NOT NULL,
    [TotalFixedSalaryAmount] decimal(18,2) NOT NULL,
    [TotalGrossSalary] decimal(18,2) NOT NULL,
    [TotalDeductions] decimal(18,2) NOT NULL,
    [TotalNetSalary] decimal(18,2) NOT NULL,
    [TotalEarnedSalaryAmount] decimal(18,2) NOT NULL,
    [TotalEmployeesProcessed] int NOT NULL,
    [PayRunDate] datetime2 NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_SalarySummaries] PRIMARY KEY ([SalarySummaryId])
);
GO

UPDATE [dbo].[MenuMasters] SET [MenuPath] = N'/bonus/bonus-report'
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc7';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'ESI Contribution Period', [MenuName] = N'ESIContributionPeriod'
WHERE [MenuID] = '929e181f-7cb1-833c-9c0e-4910570765da';
SELECT @@ROWCOUNT;

GO

CREATE UNIQUE INDEX [IX_PayHeadGroupMappings_PayHeadGroupId_CompanyBranchId] ON [dbo].[PayHeadGroupMappings] ([PayHeadGroupId], [CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251210060212_SalarySummary', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

EXEC sp_rename N'[dbo].[LeaveTypeMasters].[TotalEntitled]', N'PaidLeave', N'COLUMN';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251213063056_RenameTotalEntitledToPaidLeave', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BranchProbationSettings] ADD [DepartmentId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[BranchProbationSettings] ADD [DesignationId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[BranchProbationSettings] ADD [Status] int NOT NULL DEFAULT 1;
GO

CREATE INDEX [IX_BranchProbationSettings_DepartmentId] ON [dbo].[BranchProbationSettings] ([DepartmentId]);
GO

CREATE INDEX [IX_BranchProbationSettings_DesignationId] ON [dbo].[BranchProbationSettings] ([DesignationId]);
GO

ALTER TABLE [dbo].[BranchProbationSettings] ADD CONSTRAINT [FK_BranchProbationSettings_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([DepartmentId]);
GO

ALTER TABLE [dbo].[BranchProbationSettings] ADD CONSTRAINT [FK_BranchProbationSettings_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [dbo].[Designations] ([DesignationId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251213090342_AddColumnsToBranchProbationSetting', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '80488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '80488b66-7c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '8b35e287-cc2d-438a-b2e6-eeb45f233c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 35
WHERE [MenuID] = '1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 34
WHERE [MenuID] = '7c410b14-e4ce-4807-94e5-f061240b0f7c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 104
WHERE [MenuID] = '8b35e347-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 103
WHERE [MenuID] = '9ff760b9-d689-4595-a8d7-3ff0443ac3f9';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 105
WHERE [MenuID] = 'd3d6b137-8187-4841-8825-c0536965c55e';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('8b35e358-cc2d-438a-b2e6-eeb45f243c76', N'Regularization Type', N'RegularizationType', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/regularization-list', N'Testing', 33, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('20488b66-6c5b-46fe-f2d3-08dd49ca0c38', 'df66588c-8e38-5124-ba99-16d7ca9ee196', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('20488b66-6c5b-46fe-f2d3-08dd49ca0c78', 'df66588c-8e38-5124-ba99-16d7ca9ee196', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('74888b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e358-cc2d-438a-b2e6-eeb45f243c76', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('74898b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e358-cc2d-438a-b2e6-eeb45f243c76', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251213111317_AddedReguralizationMenu', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '67488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '69488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91188b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91288b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91388b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91488b66-6c5b-46fe-f2d3-08dd49ca0c87';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91488b66-6c5b-46fe-f2d3-08dd49ca0c97';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91588b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91588b76-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91589b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91688b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91788b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91888b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91988b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92088b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92188b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92288b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92388b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92588b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92598b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251215065245_removedEssFromAdmin', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('92288b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e357-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('92388b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e358-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251215112524_addedshiftagain', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('67488b66-6c5b-46fe-f2d3-08dd49ca0c67', '94fe850f-d059-48f2-8c2d-6833d256962b', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('74782b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e363-cc2d-438a-b2e6-eeb45f243c70', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('74784b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e363-cc2d-438a-b2e6-eeb45f243c70', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91188b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91488b66-6c5b-46fe-f2d3-08dd49ca0c87', 'a83b4bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91488b66-6c5b-46fe-f2d3-08dd49ca0c97', 'a83b5bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92588b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e360-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92598b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a83b4bd6-14a4-5e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251217093207_addedMenusForAdminApproval', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeTDSHeaders] ADD [BalanceTaxAmount] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251226082211_addcolumnEmployeetds', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeFaceDetails] (
    [EmployeeFaceDetailId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [EmployeeAttendanceSouceId] uniqueidentifier NULL,
    [ShiftId] uniqueidentifier NULL,
    [FaceDescriptor] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeFaceDetails] PRIMARY KEY ([EmployeeFaceDetailId]),
    CONSTRAINT [FK_EmployeeFaceDetails_EmployeeAttendanceSources_EmployeeAttendanceSouceId] FOREIGN KEY ([EmployeeAttendanceSouceId]) REFERENCES [dbo].[EmployeeAttendanceSources] ([EmployeeAttendanceSouceId]),
    CONSTRAINT [FK_EmployeeFaceDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EmployeeFaceDetails_Shifts_ShiftId] FOREIGN KEY ([ShiftId]) REFERENCES [dbo].[Shifts] ([ShiftID])
);
GO

CREATE INDEX [IX_EmployeeFaceDetails_EmployeeAttendanceSouceId] ON [dbo].[EmployeeFaceDetails] ([EmployeeAttendanceSouceId]);
GO

CREATE INDEX [IX_EmployeeFaceDetails_EmployeeId] ON [dbo].[EmployeeFaceDetails] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeFaceDetails_ShiftId] ON [dbo].[EmployeeFaceDetails] ([ShiftId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260101094557_addedkiosktable', N'6.0.20');
GO

COMMIT;
GO

