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

