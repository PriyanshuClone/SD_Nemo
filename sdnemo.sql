BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'SalaryYear');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [dbo].[Salaries] ALTER COLUMN [SalaryYear] nvarchar(50) NULL;
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'Month');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [dbo].[Salaries] ALTER COLUMN [Month] nvarchar(50) NOT NULL;
GO

ALTER TABLE [dbo].[OnBoardstatuses] ADD [InvitationDate] datetime2 NULL;
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBasicDetailes]') AND [c].[name] = N'EmployeeFirstName');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [dbo].[EmployeeBasicDetailes] ALTER COLUMN [EmployeeFirstName] nvarchar(200) NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260107100224_AddedInvitationDate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuRoleMappings] SET [RoleID] = '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'
WHERE [MenuRoleMappingId] = '92598b66-6c5b-56fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO


                CREATE OR ALTER VIEW EmployeeExtensionReport AS
                SELECT 
                    E.EmployeeId,
                    E.EmployeeCode,
                    CONCAT(
                        E.EmployeeFirstName, ' ',
                        ISNULL(E.EmployeeMiddleName + ' ', ''), 
                        E.EmployeeLastName
                    ) AS EmployeeName,
                    E.GroupLeader,
                    E.Status,
                    C.CompanyId,   
                    C.CompanyName,

                    CB.CompanyBranchId, 
                    CB.CompanyBranchName,

                    E.PostedInCity,
                    E.DateOfJoining,
                    E.DateOfExit,
                    EP.GenderId,
                    EP.EmployeeDob,
                    EP.MaritalStatus,
                    EP.EmployeeNationality AS EmployeeNationality,
                    EP.EmployeeBloodGroup AS EmployeeBloodGroup,
                     D.DepartmentId, 
                    D.DepartmentName,
                     DS.DesignationId,
                    DS.DesignationName,
                    EC.Email,
                    EC.PersonalEmailId AS PersonalEmailId,
                    EC.PrimaryMobileNo,
                    EC.SecondaryMobileNo,
                    EC.WorkPhoneNo,
                    EC.FloorNumber,
                    EC.SeatingType,
                    EC.ExtensionNo,
                    ES.EmployeePanno,
                    ES.EmployeePfno,
                    ES.EmployeeUanno,
                    ES.EmployeeEsino,
                    M.EmployeeId AS ManagerId,
                    M.EmployeeCode AS ManagerCode,
                    CONCAT(
                        M.EmployeeFirstName, ' ',
                        ISNULL(M.EmployeeMiddleName + ' ', ''), 
                        M.EmployeeLastName
                    ) AS ManagerName,

                    (SELECT TOP 1 EF.MemberName 
                     FROM EmployeeFamilyDetailes EF
                     WHERE EF.EmployeeId = E.EmployeeId
                       AND EF.MemberRelation = 'Father'
                       AND EF.Status = 1) AS FatherName,

                    (SELECT TOP 1 EFC.PrimaryMobileNo
                     FROM EmployeeFamilyDetailes EF
                     INNER JOIN EmployeeFamilyContactDetailes EFC ON EF.EmployeeFamilyId = EFC.EmployeeFamilyId
                     WHERE EF.EmployeeId = E.EmployeeId
                       AND (EFC.EmergencyContactNumber = 1 OR EFC.EmergencyContactNumber = 'true')
                       AND EF.Status = 1
                       AND EFC.Status = 1) AS EmergencyContactNumber,

                    (SELECT TOP 1 
                        CASE 
                            WHEN EE.EmployeeQualification LIKE 'Educational:%' THEN RIGHT(EE.EmployeeQualification, LEN(EE.EmployeeQualification) - 12)
                            WHEN EE.EmployeeQualification LIKE 'Educational %' THEN RIGHT(EE.EmployeeQualification, LEN(EE.EmployeeQualification) - 12)
                            ELSE EE.EmployeeQualification 
                        END
                     FROM EmployeeEducationDetails EE
                     WHERE EE.EmployeeId = E.EmployeeId
                       AND (EE.EmployeeQualification LIKE 'Educational%' OR EE.EmployeeQualification NOT LIKE 'Professional%')
                     ORDER BY EE.EmployeeYearOfPassing DESC) AS EmployeeQualification,

                    (SELECT TOP 1 
                        CASE 
                            WHEN EE.EmployeeQualification LIKE 'Professional:%' THEN RIGHT(EE.EmployeeQualification, LEN(EE.EmployeeQualification) - 13)
                            WHEN EE.EmployeeQualification LIKE 'Professional %' THEN RIGHT(EE.EmployeeQualification, LEN(EE.EmployeeQualification) - 13)
                            ELSE EE.EmployeeQualification 
                        END
                     FROM EmployeeEducationDetails EE
                     WHERE EE.EmployeeId = E.EmployeeId
                       AND EE.EmployeeQualification LIKE 'Professional%'
                     ORDER BY EE.EmployeeYearOfPassing DESC) AS ProfessionaleQualification,

                    (SELECT CAST(SUM(COALESCE(PE.TotalWorkingExperience, DATEDIFF(DAY, PE.DateOfJoining, PE.DateOfExit) / 365.25)) AS DECIMAL(10,2))
                     FROM PfPreviousEmployeeDetails PE
                     WHERE PE.EmployeeId = E.EmployeeId
                       AND PE.Status = 1) AS PreviousExperience,

                   CAST(DATEDIFF(DAY, E.DateOfJoining, ISNULL(E.DateOfExit, GETDATE())) / 365.25 AS DECIMAL(10,2)) AS ExperinceWithCurrentCompany,

                    CAST((
                        COALESCE((
                            SELECT SUM(COALESCE(PE.TotalWorkingExperience * 365.25, DATEDIFF(DAY, PE.DateOfJoining, PE.DateOfExit)))
                            FROM PfPreviousEmployeeDetails PE
                            WHERE PE.EmployeeId = E.EmployeeId
                              AND PE.Status = 1
                        ), 0) + DATEDIFF(DAY, E.DateOfJoining, ISNULL(E.DateOfExit, GETDATE()))
                    ) / 365.25 AS DECIMAL(10,2)) AS TotalExperience

                FROM 
                    EmployeeBasicDetailes E
                LEFT JOIN Companies C ON E.CompanyId = C.CompanyId
                LEFT JOIN CompanyBranches CB ON E.CompanyBranchId = CB.CompanyBranchId
                LEFT JOIN Departments D ON E.DepartmentId = D.DepartmentId
                LEFT JOIN Designations DS ON E.DesignationId = DS.DesignationId
                LEFT JOIN EmployeeBasicDetailes M ON E.ManagerId = M.EmployeeId
                LEFT JOIN EmployeeContactDetailes EC ON E.EmployeeId = EC.EmployeeId
                LEFT JOIN EmployeeStatutoryIdentityNos ES ON E.EmployeeId = ES.EmployeeId
                LEFT JOIN EmployeePersonalDetails EP ON E.EmployeeId = EP.EmployeeId;
            
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260120062156_Update_EmployeeExtensionReport_View', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP INDEX [IX_Salaries_BranchId] ON [dbo].[Salaries];
GO

CREATE INDEX [IX_Salaries_BranchId_Month_SalaryYear] ON [dbo].[Salaries] ([BranchId], [Month], [SalaryYear]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260120123252_OptimizeSalaryReportIndex', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeads] ADD [CompanyBranchId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_PayHeads_CompanyBranchId] ON [dbo].[PayHeads] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[PayHeads] ADD CONSTRAINT [FK_PayHeads_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260121175904_Fix_PayHeadGroupMapping_Column', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeads] DROP CONSTRAINT [FK_PayHeads_CompanyBranches_CompanyBranchId];
GO

DROP INDEX [IX_PayHeads_CompanyBranchId] ON [dbo].[PayHeads];
GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeads]') AND [c].[name] = N'CompanyBranchId');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeads] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [dbo].[PayHeads] DROP COLUMN [CompanyBranchId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260121182531_Remove_PayHead_CompanyBranchId', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [MenuName] = N'Attendance Dashboard'
WHERE [MenuID] = 'a81b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('a40d4470-4277-4f37-9dc8-8499408806a9', N'Employee Roles', N'EmployeeRole', '12fa1336-63f0-4ac0-8fcf-006ee1297141', N'/employeeSelfService/EssDashboard', N'Testing', 117, 1),
('a81b9bd6-14a4-4e72-9681-a465aabb3576', N'User Management', N'UserManagement', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/authentication/admin/user-management', N'Testing', 116, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('92088b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a90b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('61588b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a40d4470-4277-4f37-9dc8-8499408806a9', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('61688b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a40d4470-4277-4f37-9dc8-8499408806a9', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92088b66-6c5b-46fe-f2d3-08dd59ca0c67', 'a81b9bd6-14a4-4e72-9681-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92088b66-6c5b-46fe-f2d3-08dd59ca0c76', 'a81b9bd6-14a4-4e72-9681-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260123083309_AddedEssDashboardMenu', N'6.0.20');
GO

COMMIT;
GO

