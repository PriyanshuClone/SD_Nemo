BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('67488b66-6c5b-46fe-f2d3-08dd49ca0c67', '94fe850f-d059-48f2-8c2d-6833d256962b', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('74782b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e363-cc2d-438a-b2e6-eeb45f243c70', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('74784b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e363-cc2d-438a-b2e6-eeb45f243c70', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91188b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91488b66-6c5b-46fe-f2d3-08dd49ca0c87', 'a83b4bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91488b66-6c5b-46fe-f2d3-08dd49ca0c97', 'a83b5bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92588b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e360-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92598b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a83b4bd6-14a4-5e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251217093207_addedMenusForAdminApproval', N'6.0.20');
GO

COMMIT;
GO

