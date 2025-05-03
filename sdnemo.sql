BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanPayments]') AND [c].[name] = N'Remarks');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanPayments] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [dbo].[EmployeeLoanPayments] DROP COLUMN [Remarks];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250421114645_RemoveRemarkColunm', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [LoanStatus] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250421115056_addLoanStatus_LoanPayment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Companies] ADD [TenantSchema] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250424102841_TenantSchema_Company', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[CompanyGroups] ADD [Email] nvarchar(256) NULL;
GO

CREATE INDEX [IX_CompanyGroups_Email] ON [dbo].[CompanyGroups] ([Email]);
GO

ALTER TABLE [dbo].[CompanyGroups] ADD CONSTRAINT [FK_CompanyGroups_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Email]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250424112238_USERLink_CompanyGroup', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('de778a2c-349d-4345-ba10-2e09658c4358', N'Loan Supervisor', N'LoanSupervisor', 'adc1ec46-6c68-410a-b198-a128ab856b31', N'/loan/loanSupervisor', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('de788a2c-349d-4345-ba10-2e09658c4358', N'Loan Report', N'LoanReport', 'adc1ec46-6c68-410a-b198-a128ab856b31', N'/loan/loanManagement', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('51188b66-6c5b-46fe-f2d3-08dd49ca0c67', 'de778a2c-349d-4345-ba10-2e09658c4358', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('51288b66-6c5b-46fe-f2d3-08dd49ca0c67', 'de788a2c-349d-4345-ba10-2e09658c4358', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250502080034_LoanReport_MenuData', N'6.0.20');
GO

COMMIT;
GO

