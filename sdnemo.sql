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

