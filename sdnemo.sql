BEGIN TRANSACTION;
GO

EXEC sp_rename N'[dbo].[LeaveTypeMasters].[TotalEntitled]', N'PaidLeave', N'COLUMN';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251213063056_RenameTotalEntitledToPaidLeave', N'6.0.20');
GO

COMMIT;
GO

