BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('929e181f-7cb1-833c-9c0e-4910570765da', N'ESI Rule', N'ESIRule', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/esiCalculationMonthLimit', N'Testing', 115, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('86488b66-6c5b-46fe-f2d3-08dd49ca0c69', '929e181f-7cb1-433c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('86488b66-7c5b-46fe-f2d3-08dd49ca0c69', '929e181f-7cb1-433c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('20488b66-6c5b-46fe-f2d3-08dd49ca0c68', '929e181f-7cb1-833c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('20488b66-6c5b-46fe-f2d3-08dd49ca0c69', '929e181f-7cb1-833c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251121071042_AddedESIRuleMenu', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP INDEX [IX_PayHeadGroups_PayHeadGroupName] ON [dbo].[PayHeadGroups];
GO

DROP INDEX [IX_PayHeadGroupMappings_PayHeadGroupId] ON [dbo].[PayHeadGroupMappings];
GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc8';
SELECT @@ROWCOUNT;

GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadGroups]') AND [c].[name] = N'PayHeadGroupName');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadGroups] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [dbo].[PayHeadGroups] ALTER COLUMN [PayHeadGroupName] nvarchar(max) NOT NULL;
GO

CREATE TABLE [dbo].[SalarySummaries] (
    [SalarySummaryId] uniqueidentifier NOT NULL,
    [Month] nvarchar(max) NOT NULL,
    [SalaryYear] nvarchar(max) NOT NULL,
    [TotalFixedSalaryAmount] decimal(18,2) NOT NULL,
    [TotalGrossSalary] decimal(18,2) NOT NULL,
    [TotalDeductions] decimal(18,2) NOT NULL,
    [TotalNetSalary] decimal(18,2) NOT NULL,
    [TotalEarnedSalaryAmount] decimal(18,2) NOT NULL,
    [TotalEmployeesProcessed] int NOT NULL,
    [PayRunDate] datetime2 NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_SalarySummaries] PRIMARY KEY ([SalarySummaryId])
);
GO

UPDATE [dbo].[MenuMasters] SET [MenuPath] = N'/bonus/bonus-report'
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc7';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'ESI Contribution Period', [MenuName] = N'ESIContributionPeriod'
WHERE [MenuID] = '929e181f-7cb1-833c-9c0e-4910570765da';
SELECT @@ROWCOUNT;

GO

CREATE UNIQUE INDEX [IX_PayHeadGroupMappings_PayHeadGroupId_CompanyBranchId] ON [dbo].[PayHeadGroupMappings] ([PayHeadGroupId], [CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251210060212_SalarySummary', N'6.0.20');
GO

COMMIT;
GO

