BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[SalaryFreezings] ADD [SalaryYear] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251210115944_AddSalaryYearToSalaryFreezing', N'6.0.20');
GO

COMMIT;
GO

