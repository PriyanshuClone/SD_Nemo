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

BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'SalaryYear');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [dbo].[Salaries] ALTER COLUMN [SalaryYear] nvarchar(50) NULL;
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'Month');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [dbo].[Salaries] ALTER COLUMN [Month] nvarchar(50) NOT NULL;
GO

ALTER TABLE [dbo].[OnBoardstatuses] ADD [InvitationDate] datetime2 NULL;
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBasicDetailes]') AND [c].[name] = N'EmployeeFirstName');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [dbo].[EmployeeBasicDetailes] ALTER COLUMN [EmployeeFirstName] nvarchar(200) NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260107100224_AddedInvitationDate', N'6.0.20');
GO

COMMIT;
GO

