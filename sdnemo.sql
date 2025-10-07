BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId];
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId];
GO

ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [FK_EmployeeAttendances_UtilityFinancialYears_UtilityFinancialYearId];
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] DROP CONSTRAINT [FK_EmployeeleaveDetails_LeaveTypeMasters_LeavetypeId];
GO

ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [FK_EmployeeMovements_AttendenceSources_SourceID];
GO

ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [FK_EmployeeMovements_EmployeeBasicDetailes_EmployeeId];
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId];
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId];
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeavetypeId];
GO

ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [FK_LeaveTypeMasters_EmployeeBasicDetailes_EmployeeId];
GO

DROP TABLE [dbo].[EmployeeLeavesTakens];
GO

DROP TABLE [dbo].[LeaveRequestStatuses];
GO

DROP TABLE [dbo].[LeaveSettingMasters];
GO

DROP TABLE [dbo].[Weeklyoffs];
GO

DROP TABLE [dbo].[EmployeeAllowedLeaves];
GO

DROP TABLE [dbo].[AttendenceModuleSetups];
GO

DROP TABLE [dbo].[LeavesPolicies];
GO

DROP TABLE [dbo].[LeavesType];
GO

DROP INDEX [IX_LeaveTypeMasters_EmployeeId] ON [dbo].[LeaveTypeMasters];
GO

DROP INDEX [IX_LeaveApplys_EmployeeAttendanceId] ON [dbo].[LeaveApplys];
GO

DROP INDEX [IX_LeaveApplys_LeaveSettingMasterId] ON [dbo].[LeaveApplys];
GO

DROP INDEX [IX_EmployeeMovements_EmployeeId] ON [dbo].[EmployeeMovements];
GO

DROP INDEX [IX_AttendanceRegularizationRequests_LeaveSettingMasterId] ON [dbo].[AttendanceRegularizationRequests];
GO

DROP INDEX [IX_AttendanceRegularizationRequests_LeavetypeId] ON [dbo].[AttendanceRegularizationRequests];
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveTypeMasters]') AND [c].[name] = N'EmployeeId');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [dbo].[LeaveTypeMasters] DROP COLUMN [EmployeeId];
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'EmployeeAttendanceId');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [dbo].[LeaveApplys] DROP COLUMN [EmployeeAttendanceId];
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [dbo].[LeaveApplys] DROP COLUMN [LeaveSettingMasterId];
GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeMovements]') AND [c].[name] = N'EmployeeId');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [dbo].[EmployeeMovements] DROP COLUMN [EmployeeId];
GO

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP COLUMN [LeaveSettingMasterId];
GO

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'LeavetypeId');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP COLUMN [LeavetypeId];
GO

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'RegularizationTypeName');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP COLUMN [RegularizationTypeName];
GO

EXEC sp_rename N'[dbo].[LeaveApplys].[LeavetypeId]', N'LeaveTypeMasterId', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[LeaveApplys].[IX_LeaveApplys_LeavetypeId]', N'IX_LeaveApplys_LeaveTypeMasterId', N'INDEX';
GO

EXEC sp_rename N'[dbo].[EmployeeMovements].[SourceID]', N'EmployeeAttendanceSouceId', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[EmployeeMovements].[IX_EmployeeMovements_SourceID]', N'IX_EmployeeMovements_EmployeeAttendanceSouceId', N'INDEX';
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

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [LeaveType] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ProRatedAccrual] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ProbationLeaveAccrual] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ProbationPeriod] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [RegularLeaveAccrual] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] ADD [LeaveTypeMasterId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [ApprovedBy] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [ApprovedDate] datetime2 NULL;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [EndDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

CREATE INDEX [IX_EmployeeleaveDetails_LeaveTypeMasterId] ON [dbo].[EmployeeleaveDetails] ([LeaveTypeMasterId]);
GO

CREATE INDEX [IX_EmployeeAttendanceSources_EmployeeId] ON [dbo].[EmployeeAttendanceSources] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeAttendanceSources_SourceID] ON [dbo].[EmployeeAttendanceSources] ([SourceID]);
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD CONSTRAINT [FK_EmployeeAttendances_LeaveYears_LeaveYearId] FOREIGN KEY ([LeaveYearId]) REFERENCES [dbo].[LeaveYears] ([LeaveYearId]);
GO

ALTER TABLE [dbo].[EmployeeAttendanceSources] ADD CONSTRAINT [FK_EmployeeAttendanceSources_AttendenceSources_SourceID] FOREIGN KEY ([SourceID]) REFERENCES [dbo].[AttendenceSources] ([SourceID]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[EmployeeAttendanceSources] ADD CONSTRAINT [FK_EmployeeAttendanceSources_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] ADD CONSTRAINT [FK_EmployeeleaveDetails_LeaveTypeMasters_LeaveTypeMasterId] FOREIGN KEY ([LeaveTypeMasterId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] ADD CONSTRAINT [FK_EmployeeleaveDetails_LeaveYears_LeaveYearId] FOREIGN KEY ([LeaveYearId]) REFERENCES [dbo].[LeaveYears] ([LeaveYearId]);
GO

ALTER TABLE [dbo].[EmployeeMovements] ADD CONSTRAINT [FK_EmployeeMovements_EmployeeAttendanceSources_EmployeeAttendanceSouceId] FOREIGN KEY ([EmployeeAttendanceSouceId]) REFERENCES [dbo].[EmployeeAttendanceSources] ([EmployeeAttendanceSouceId]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeaveTypeMasterId] FOREIGN KEY ([LeaveTypeMasterId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251006091558_UpdatedAttendanceTables', N'6.0.20');
GO

COMMIT;
GO

