BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[BranchLeaveEncashmentSettings] (
    [BranchLeaveId] uniqueidentifier NOT NULL,
    [CompanyBranchId] uniqueidentifier NULL,
    [MaxEncashmentDays] int NULL,
    [MinLeaveBalance] int NULL,
    [TaxExemptionLimit] decimal(18,2) NULL,
    [TDSRate] decimal(18,2) NULL,
    [Remark] nvarchar(500) NULL,
    [Status] int NULL,
    CONSTRAINT [PK_BranchLeaveEncashmentSettings] PRIMARY KEY ([BranchLeaveId]),
    CONSTRAINT [FK_BranchLeaveEncashmentSettings_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId])
);
GO

CREATE INDEX [IX_BranchLeaveEncashmentSettings_CompanyBranchId] ON [dbo].[BranchLeaveEncashmentSettings] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930064831_addtblbranchleaveemcashment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[LeaveYears] (
    [LeaveYearId] uniqueidentifier NOT NULL,
    [LeaveYearName] nvarchar(max) NULL,
    [LeaveyearStartDate] nvarchar(max) NULL,
    [LeaveyearEndDate] nvarchar(max) NULL,
    [Status] int NULL,
    [CompanyId] uniqueidentifier NULL,
    CONSTRAINT [PK_LeaveYears] PRIMARY KEY ([LeaveYearId]),
    CONSTRAINT [FK_LeaveYears_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId])
);
GO

CREATE INDEX [IX_LeaveYears_CompanyId] ON [dbo].[LeaveYears] ([CompanyId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930094158_Addtblleaveyear', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[SandBoxAPIRequests] (
    [SandBoxAPIRequestID] uniqueidentifier NOT NULL,
    [DateTime] datetime2 NOT NULL,
    [Data] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_SandBoxAPIRequests] PRIMARY KEY ([SandBoxAPIRequestID])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930112543_SandBoxAPIRequesttbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[SandBoxAPIResponses] (
    [SandBoxAPIResponseID] uniqueidentifier NOT NULL,
    [Code] nvarchar(max) NOT NULL,
    [Timestamp] datetime2 NOT NULL,
    [Data] nvarchar(max) NOT NULL,
    [Transaction_ID] nvarchar(max) NOT NULL,
    [SandBoxAPIRequestID] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_SandBoxAPIResponses] PRIMARY KEY ([SandBoxAPIResponseID])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930113226_SandBoxAPIResponsetbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[SandBoxAPIResponses]') AND [c].[name] = N'Timestamp');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[SandBoxAPIResponses] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [dbo].[SandBoxAPIResponses] DROP COLUMN [Timestamp];
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[SandBoxAPIResponses]') AND [c].[name] = N'Code');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[SandBoxAPIResponses] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [dbo].[SandBoxAPIResponses] ALTER COLUMN [Code] int NOT NULL;
GO

CREATE INDEX [IX_SandBoxAPIResponses_SandBoxAPIRequestID] ON [dbo].[SandBoxAPIResponses] ([SandBoxAPIRequestID]);
GO

ALTER TABLE [dbo].[SandBoxAPIResponses] ADD CONSTRAINT [FK_SandBoxAPIResponses_SandBoxAPIRequests_SandBoxAPIRequestID] FOREIGN KEY ([SandBoxAPIRequestID]) REFERENCES [dbo].[SandBoxAPIRequests] ([SandBoxAPIRequestID]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930120745_SandBoxAPIResponseUpdateColumntbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[SandBoxAPIResponses] ADD [Timestamp] bigint NOT NULL DEFAULT CAST(0 AS bigint);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930121008_SandBoxAPIResponseaddColumn', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[TenantTDSSubscriptions] (
    [TenantTDSSubscriptionID] uniqueidentifier NOT NULL,
    [SchemaName] nvarchar(max) NOT NULL,
    [Month] int NOT NULL,
    [Year] int NOT NULL,
    [APIHitCount] int NOT NULL,
    [BranchID] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_TenantTDSSubscriptions] PRIMARY KEY ([TenantTDSSubscriptionID]),
    CONSTRAINT [FK_TenantTDSSubscriptions_CompanyBranches_BranchID] FOREIGN KEY ([BranchID]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_TenantTDSSubscriptions_BranchID] ON [dbo].[TenantTDSSubscriptions] ([BranchID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930123805_TenantTDSSubscriptiontbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeLeaveEncashments] (
    [EmployeeLeaveEncashmentId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NULL,
    [LeaveYearId] uniqueidentifier NULL,
    [LeavetypeId] uniqueidentifier NULL,
    [ApplicationDate] nvarchar(max) NULL,
    [NoOfDaysToEncash] int NULL,
    [Reason] nvarchar(max) NULL,
    [Basic] decimal(18,2) NULL,
    [DA] decimal(18,2) NULL,
    [NetAmount] decimal(18,2) NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_EmployeeLeaveEncashments] PRIMARY KEY ([EmployeeLeaveEncashmentId]),
    CONSTRAINT [FK_EmployeeLeaveEncashments_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
    CONSTRAINT [FK_EmployeeLeaveEncashments_LeaveTypeMasters_LeavetypeId] FOREIGN KEY ([LeavetypeId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]),
    CONSTRAINT [FK_EmployeeLeaveEncashments_LeaveYears_LeaveYearId] FOREIGN KEY ([LeaveYearId]) REFERENCES [dbo].[LeaveYears] ([LeaveYearId])
);
GO

CREATE INDEX [IX_EmployeeLeaveEncashments_EmployeeId] ON [dbo].[EmployeeLeaveEncashments] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeLeaveEncashments_LeavetypeId] ON [dbo].[EmployeeLeaveEncashments] ([LeavetypeId]);
GO

CREATE INDEX [IX_EmployeeLeaveEncashments_LeaveYearId] ON [dbo].[EmployeeLeaveEncashments] ([LeaveYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251001062146_AddtblEmployeeleaveencashment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [Encashable] bit NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251001101319_Addcolumnintotblleavemastertbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId];
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId];
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [FK_AttendanceRegularizationRequests_RegularizationTypeMasters_RegularizationTypeId];
GO

ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [FK_EmployeeAttendances_UtilityFinancialYears_UtilityFinancialYearId];
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] DROP CONSTRAINT [FK_EmployeeleaveDetails_LeaveTypeMasters_LeavetypeId];
GO

ALTER TABLE [dbo].[EmployeeLeavesTakens] DROP CONSTRAINT [FK_EmployeeLeavesTakens_EmployeeAllowedLeaves_EmployeeAllowedLeavesId];
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId];
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId];
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeavetypeId];
GO

ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [FK_LeaveTypeMasters_EmployeeBasicDetailes_EmployeeId];
GO

DROP TABLE [dbo].[EmployeeAllowedLeaves];
GO

DROP TABLE [dbo].[LeaveRequestStatuses];
GO

DROP TABLE [dbo].[LeaveSettingMasters];
GO

DROP TABLE [dbo].[Weeklyoffs];
GO

DROP TABLE [dbo].[LeavesPolicies];
GO

DROP TABLE [dbo].[AttendenceModuleSetups];
GO

DROP TABLE [dbo].[LeavesType];
GO

DROP INDEX [IX_LeaveTypeMasters_EmployeeId] ON [dbo].[LeaveTypeMasters];
GO

DROP INDEX [IX_LeaveApplys_LeaveSettingMasterId] ON [dbo].[LeaveApplys];
GO

DROP INDEX [IX_EmployeeLeavesTakens_EmployeeAllowedLeavesId] ON [dbo].[EmployeeLeavesTakens];
GO

DROP INDEX [IX_AttendanceRegularizationRequests_LeaveSettingMasterId] ON [dbo].[AttendanceRegularizationRequests];
GO

DROP INDEX [IX_AttendanceRegularizationRequests_LeavetypeId] ON [dbo].[AttendanceRegularizationRequests];
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveTypeMasters]') AND [c].[name] = N'EmployeeId');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [dbo].[LeaveTypeMasters] DROP COLUMN [EmployeeId];
GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [dbo].[LeaveApplys] DROP COLUMN [LeaveSettingMasterId];
GO

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLeavesTakens]') AND [c].[name] = N'EmployeeAllowedLeavesId');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLeavesTakens] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [dbo].[EmployeeLeavesTakens] DROP COLUMN [EmployeeAllowedLeavesId];
GO

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP COLUMN [LeaveSettingMasterId];
GO

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'LeavetypeId');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP COLUMN [LeavetypeId];
GO

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'RegularizationTypeName');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP COLUMN [RegularizationTypeName];
GO

EXEC sp_rename N'[dbo].[LeaveTypeMasters].[LeavetypeName]', N'LeaveTypeName', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[LeaveApplys].[LeavetypeId]', N'LeaveTypeMasterId', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[LeaveApplys].[IX_LeaveApplys_LeavetypeId]', N'IX_LeaveApplys_LeaveTypeMasterId', N'INDEX';
GO

EXEC sp_rename N'[dbo].[EmployeeleaveDetails].[LeavetypeId]', N'LeaveYearId', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[EmployeeleaveDetails].[IX_EmployeeleaveDetails_LeavetypeId]', N'IX_EmployeeleaveDetails_LeaveYearId', N'INDEX';
GO

EXEC sp_rename N'[dbo].[EmployeeAttendances].[UtilityFinancialYearId]', N'LeaveYearId', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[EmployeeAttendances].[Statu]', N'Status', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[AttendanceRegularizationRequests].[DateOfRegularization]', N'StartDate', N'COLUMN';
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [AccrualDay] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [AccrualFrequency] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [EmployeeBasicDetailEmployeeId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ProRatedAccrual] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ProbationLeaveAccrual] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ProbationPeriod] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [RegularLeaveAccrual] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

DROP INDEX [IX_LeaveApplys_EmployeeAttendanceId] ON [dbo].[LeaveApplys];
DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'EmployeeAttendanceId');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [dbo].[LeaveApplys] ALTER COLUMN [EmployeeAttendanceId] uniqueidentifier NOT NULL;
ALTER TABLE [dbo].[LeaveApplys] ADD DEFAULT '00000000-0000-0000-0000-000000000000' FOR [EmployeeAttendanceId];
CREATE INDEX [IX_LeaveApplys_EmployeeAttendanceId] ON [dbo].[LeaveApplys] ([EmployeeAttendanceId]);
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] ADD [LeaveTypeMasterId] uniqueidentifier NULL;
GO

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'RegularizationTypeId');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] ALTER COLUMN [RegularizationTypeId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [ApprovedBy] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [ApprovedDate] datetime2 NULL;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [EndDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

CREATE INDEX [IX_LeaveTypeMasters_EmployeeBasicDetailEmployeeId] ON [dbo].[LeaveTypeMasters] ([EmployeeBasicDetailEmployeeId]);
GO

CREATE INDEX [IX_EmployeeleaveDetails_LeaveTypeMasterId] ON [dbo].[EmployeeleaveDetails] ([LeaveTypeMasterId]);
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD CONSTRAINT [FK_AttendanceRegularizationRequests_RegularizationTypeMasters_RegularizationTypeId] FOREIGN KEY ([RegularizationTypeId]) REFERENCES [dbo].[RegularizationTypeMasters] ([RegularizationTypeId]);
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD CONSTRAINT [FK_EmployeeAttendances_LeaveYears_LeaveYearId] FOREIGN KEY ([LeaveYearId]) REFERENCES [dbo].[LeaveYears] ([LeaveYearId]);
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] ADD CONSTRAINT [FK_EmployeeleaveDetails_LeaveTypeMasters_LeaveTypeMasterId] FOREIGN KEY ([LeaveTypeMasterId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] ADD CONSTRAINT [FK_EmployeeleaveDetails_LeaveYears_LeaveYearId] FOREIGN KEY ([LeaveYearId]) REFERENCES [dbo].[LeaveYears] ([LeaveYearId]);
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId] FOREIGN KEY ([EmployeeAttendanceId]) REFERENCES [dbo].[EmployeeAttendances] ([EmployeeAttendanceId]);
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeaveTypeMasterId] FOREIGN KEY ([LeaveTypeMasterId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD CONSTRAINT [FK_LeaveTypeMasters_EmployeeBasicDetailes_EmployeeBasicDetailEmployeeId] FOREIGN KEY ([EmployeeBasicDetailEmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251008050755_UpdatedAttendanceTables', N'6.0.20');
GO

COMMIT;
GO

