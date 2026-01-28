BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeEsiDetails] ADD [Applicable] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260126193855_AddApplicableColumnToEsiDetails', N'6.0.20');
GO

COMMIT;
GO

