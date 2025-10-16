BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'Source');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [dbo].[LeaveApplys] DROP COLUMN [Source];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251013104208_RemoveColumnFromLeaveApply', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveTypeMasters]') AND [c].[name] = N'PaidLeave');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [dbo].[LeaveTypeMasters] DROP COLUMN [PaidLeave];
GO

EXEC sp_rename N'[dbo].[LeaveTypeMasters].[ProbationPeriod]', N'TotalEntitled', N'COLUMN';
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveTypeMasters]') AND [c].[name] = N'ProRatedAccrual');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [dbo].[LeaveTypeMasters] ALTER COLUMN [ProRatedAccrual] tinyint NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251013111315_RemoveColumnFromLeaveTypeMaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [IsOnProbation] tinyint NOT NULL DEFAULT CAST(0 AS tinyint);
GO

CREATE TABLE [dbo].[BranchProbationSettings] (
    [BranchProbationSettingId] uniqueidentifier NOT NULL,
    [CompanyBranchId] uniqueidentifier NOT NULL,
    [ProbationPeriodDays] int NOT NULL,
    [IsProbationMandatory] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_BranchProbationSettings] PRIMARY KEY ([BranchProbationSettingId]),
    CONSTRAINT [FK_BranchProbationSettings_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_BranchProbationSettings_CompanyBranchId] ON [dbo].[BranchProbationSettings] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251013112628_TableBranchProbationSettingtbl', N'6.0.20');
GO

COMMIT;
GO

