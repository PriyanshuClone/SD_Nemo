BEGIN TRANSACTION;
GO

DROP TABLE [dbo].[Audit_AttendenceSources];
GO

DELETE FROM [__EFMigrationsHistory]
WHERE [MigrationId] = N'20251018100516_Audit_Attendencesource';
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP TABLE [dbo].[Audit_EmployeeEsiDetails];
GO

DELETE FROM [__EFMigrationsHistory]
WHERE [MigrationId] = N'20251018061622_addAudit_Employeeesidetail';
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP TABLE [dbo].[Audit_Employeepfdetails];
GO

DROP TABLE [dbo].[Audit_Employeevpfdetails];
GO

DELETE FROM [__EFMigrationsHistory]
WHERE [MigrationId] = N'20251017111427_Audit_pfandvpfdetails';
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP TABLE [dbo].[Audit_PayHeadTemplateDetails];
GO

DELETE FROM [__EFMigrationsHistory]
WHERE [MigrationId] = N'20251017063546_Audit_Payheadtemplatedetails';
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP TABLE [dbo].[Audit_PayHeadTemplates];
GO

DELETE FROM [__EFMigrationsHistory]
WHERE [MigrationId] = N'20251017061309_Audit_Payheadtemplate';
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = 'a83b4bd6-14a4-5e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = 'df66588c-8e38-5124-ba99-16d7ca9ee196';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Gratuity calculation'
WHERE [MenuID] = '14fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'AnnualComponent'
WHERE [MenuID] = '22544069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Appraisel letter'
WHERE [MenuID] = '22644069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'On Boarding'
WHERE [MenuID] = '22744069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Arrear masterr'
WHERE [MenuID] = '32fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Arrear Calculation'
WHERE [MenuID] = '33fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Arrear Report'
WHERE [MenuID] = '34fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 84
WHERE [MenuID] = '94fe850f-d059-48f2-8c2d-6833d256962b';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Defination'
WHERE [MenuID] = '97c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'MenuMaster'
WHERE [MenuID] = 'a40d4470-4277-4f37-9dc8-8499408806a8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 79
WHERE [MenuID] = 'a83b4bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 82
WHERE [MenuID] = 'a83b5bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 78
WHERE [MenuID] = 'a83b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Loan apply', [SrNo] = 81
WHERE [MenuID] = 'a86b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 85
WHERE [MenuID] = 'a89b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 100
WHERE [MenuID] = 'a90b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 86
WHERE [MenuID] = 'a91b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'MenuRole'
WHERE [MenuID] = 'c6dd7c37-88f2-4235-8094-4e4a0b4495b8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 83
WHERE [MenuID] = 'df65a9d2-1413-4e71-bc21-43cd4cc73e78';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Minimun Wages'
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee194';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Finacial Dashboard'
WHERE [MenuID] = 'f310197b-f0fd-4e96-bc3d-0e3cfae31029';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Companygroup'
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247043';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'FinancialYear'
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247045';
SELECT @@ROWCOUNT;

GO

DELETE FROM [__EFMigrationsHistory]
WHERE [MigrationId] = N'20251016113725_AddedProbationMenu';
GO

COMMIT;
GO

