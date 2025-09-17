BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeavetypeId];
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'LeavetypeId');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [dbo].[LeaveApplys] ALTER COLUMN [LeavetypeId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[LeaveApplys] ADD [EmployeeAttendanceId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[LeaveApplys] ADD [Source] nvarchar(max) NOT NULL DEFAULT N'';
GO

CREATE INDEX [IX_LeaveApplys_EmployeeAttendanceId] ON [dbo].[LeaveApplys] ([EmployeeAttendanceId]);
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId] FOREIGN KEY ([EmployeeAttendanceId]) REFERENCES [dbo].[EmployeeAttendances] ([EmployeeAttendanceId]);
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeavetypeId] FOREIGN KEY ([LeavetypeId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250908120624_addcolumnnullableintolleaveapply', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeavesPolicies] DROP CONSTRAINT [FK_LeavesPolicies_LeavesTypes_LeavesTypeId];
GO

ALTER TABLE [dbo].[LeavesTypes] DROP CONSTRAINT [PK_LeavesTypes];
GO

EXEC sp_rename N'[dbo].[LeavesTypes]', N'LeavesType';
GO

ALTER TABLE [dbo].[LeavesType] ADD CONSTRAINT [PK_LeavesType] PRIMARY KEY ([LeavesTypeId]);
GO

ALTER TABLE [dbo].[LeavesPolicies] ADD CONSTRAINT [FK_LeavesPolicies_LeavesType_LeavesTypeId] FOREIGN KEY ([LeavesTypeId]) REFERENCES [dbo].[LeavesType] ([LeavesTypeId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250909040646_removetable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId];
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [dbo].[LeaveApplys] ALTER COLUMN [LeaveSettingMasterId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId] FOREIGN KEY ([LeaveSettingMasterId]) REFERENCES [dbo].[LeaveSettingMasters] ([LeaveSettingMasterId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250909084045_nullableleavesettingintoleaveapply', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[ShiftChangeAndSwaps] ADD [ToDate] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250912050322_FromDateToDateShiftChangeAndSwap', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[ShiftAllocations] ADD [Status] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250912052322_statusColinShiftAllocation', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[OnBoardstatuses] (
    [BoardId] uniqueidentifier NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_OnBoardstatuses] PRIMARY KEY ([BoardId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250915063649_Adtblonboard', N'6.0.20');
GO

COMMIT;
GO

