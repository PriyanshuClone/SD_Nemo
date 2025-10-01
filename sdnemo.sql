BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBasicDetailes]') AND [c].[name] = N'BiometricCode');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP COLUMN [BiometricCode];
GO

CREATE TABLE [dbo].[EmployeeAttendanceSources] (
    [EmployeeAttendanceSouceId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [SourceID] uniqueidentifier NOT NULL,
    [BiometricCode] int NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeAttendanceSources] PRIMARY KEY ([EmployeeAttendanceSouceId])
);
GO

UPDATE [dbo].[MenuMasters] SET [MenuPath] = N'/employee/dashboardOnboarding'
WHERE [MenuID] = '22744069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 103
WHERE [MenuID] = '8b35e357-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 104
WHERE [MenuID] = '8b35e358-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 105
WHERE [MenuID] = '8b35e359-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 106
WHERE [MenuID] = '8b35e360-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 107
WHERE [MenuID] = '8b35e361-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 108
WHERE [MenuID] = '8b35e362-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 109
WHERE [MenuID] = '8b35e363-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('22844069-4752-4c14-af1c-000beeb4f11c', N'Biometric Allocation', N'BiometricAllocation', '22144069-4752-4c14-af1c-000beeb4f11c', N'/employee/employeeBiometric', N'Testing', 101, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250920133137_AddTblEmployeeAttendanceSource', N'6.0.20');
GO

COMMIT;
GO

