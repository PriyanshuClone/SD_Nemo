BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 34
WHERE [MenuID] = '1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 33
WHERE [MenuID] = '7c410b14-e4ce-4807-94e5-f061240b0f7c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 105
WHERE [MenuID] = '8b35e287-cc2d-438a-b2e6-eeb45f233c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 103
WHERE [MenuID] = '8b35e347-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 31
WHERE [MenuID] = '8b35e357-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 32
WHERE [MenuID] = '8b35e358-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 35
WHERE [MenuID] = '9ff760b9-d689-4595-a8d7-3ff0443ac3f9';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 104
WHERE [MenuID] = 'd3d6b137-8187-4841-8825-c0536965c55e';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('92598b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a83b4bd6-14a4-5e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92598b66-6c5b-46fe-f2d3-18dd49ca0c67', 'a83b4bd6-14a4-5e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92598b66-6c5b-56fe-f2d3-08dd49ca0c67', 'a83b4bd6-14a4-5e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92599b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a83b4bd6-14a4-5e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251030081147_AddedReguralizationApproval', N'6.0.20');
GO

COMMIT;
GO

