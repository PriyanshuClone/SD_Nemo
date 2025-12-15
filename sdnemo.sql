BEGIN TRANSACTION;
GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '80488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '80488b66-7c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '8b35e287-cc2d-438a-b2e6-eeb45f233c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 35
WHERE [MenuID] = '1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 34
WHERE [MenuID] = '7c410b14-e4ce-4807-94e5-f061240b0f7c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 104
WHERE [MenuID] = '8b35e347-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 103
WHERE [MenuID] = '9ff760b9-d689-4595-a8d7-3ff0443ac3f9';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 105
WHERE [MenuID] = 'd3d6b137-8187-4841-8825-c0536965c55e';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('8b35e358-cc2d-438a-b2e6-eeb45f243c76', N'Regularization Type', N'RegularizationType', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/regularization-list', N'Testing', 33, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('20488b66-6c5b-46fe-f2d3-08dd49ca0c38', 'df66588c-8e38-5124-ba99-16d7ca9ee196', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('20488b66-6c5b-46fe-f2d3-08dd49ca0c78', 'df66588c-8e38-5124-ba99-16d7ca9ee196', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('74888b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e358-cc2d-438a-b2e6-eeb45f243c76', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('74898b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e358-cc2d-438a-b2e6-eeb45f243c76', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251213111317_AddedReguralizationMenu', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '67488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '69488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91188b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91288b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91388b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91488b66-6c5b-46fe-f2d3-08dd49ca0c87';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91488b66-6c5b-46fe-f2d3-08dd49ca0c97';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91588b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91588b76-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91589b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91688b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91788b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91888b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91988b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92088b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92188b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92288b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92388b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92588b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92598b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251215065245_removedEssFromAdmin', N'6.0.20');
GO

COMMIT;
GO

