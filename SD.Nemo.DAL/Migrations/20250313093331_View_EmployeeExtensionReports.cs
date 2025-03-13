using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class View_EmployeeExtensionReports : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        CREATE VIEW EmployeeExtensionReport AS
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
               C.CompanyName,
               CB.CompanyBranchName,
               E.DateOfJoining,
               E.DateOfExit,
               EP.GenderId,
               EP.EmployeeDob,
               EP.MaritalStatus,
               EP.EmployeeNationality AS EmployeeNationality,
               EP.EmployeeBloodGroup AS EmployeeBloodGroup,
               D.DepartmentName,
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
               Es.EmployeeUanno,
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
              AND EF.MemberName = 'Father'
              AND EF.Status = 1) AS FatherName,

            (SELECT TOP 1 EFC.PrimaryMobileNo
             FROM EmployeeFamilyDetailes EF
                 INNER JOIN EmployeeFamilyContactDetailes EFC ON EF.EmployeeFamilyId = EFC.EmployeeFamilyId
                 WHERE EF.EmployeeId = E.EmployeeId
                 AND EFC.EmergencyContactNumber = 'true'
                 AND EF.Status = 1
                 AND EFC.Status = 1
                 AND EF.EmployeeFamilyId = EFC.EmployeeFamilyId) AS EmergencyContactNumber,

             (SELECT TOP 1 RIGHT(EmployeeQualification, LEN(EmployeeQualification) - 12)
             FROM EmployeeEducationDetails EE
             WHERE EE.EmployeeId = E.EmployeeId
	            And EE.EmployeeQualification Like 'Educational%'
               ORDER BY EE.EmployeeYearOfPassing DESC) AS EmployeeQualification,

	        (SELECT TOP 1 RIGHT(EmployeeQualification, LEN(EmployeeQualification) - 13) 
               FROM EmployeeEducationDetails EE
               WHERE EE.EmployeeId = E.EmployeeId
	           And EE.EmployeeQualification Like 'Professional%'
               ORDER BY EE.EmployeeYearOfPassing DESC) AS ProfessionaleQualification,
             
              (SELECT 
                CAST(DATEDIFF(MONTH, PE.DateOfJoining, PE.DateOfExit) / 12 AS VARCHAR) + ' Years ' +
                CAST(DATEDIFF(MONTH, PE.DateOfJoining, PE.DateOfExit) % 12 AS VARCHAR) + ' Months'
                FROM PfPreviousEmployeeDetails PE
                WHERE PE.EmployeeId = E.EmployeeId
                ORDER BY PE.DateOfExit DESC
                OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY) AS PreviousExperience,

	            CONCAT(
              DATEDIFF(YEAR, E.DateOfJoining, GETDATE()), ' Years, ', 
              DATEDIFF(MONTH, E.DateOfJoining, GETDATE()) % 12, ' Months'
              ) AS ExperinceWithCurrentCompany,  

                  CONCAT(
              COALESCE((SELECT DATEDIFF(YEAR, PE.DateOfJoining, PE.DateOfExit)
                  FROM PfPreviousEmployeeDetails PE
                  WHERE PE.EmployeeId = E.EmployeeId
                  ORDER BY PE.DateOfExit DESC
                  OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY), 0) 
              + DATEDIFF(YEAR, E.DateOfJoining, GETDATE()), ' Years, ',
        
              COALESCE((SELECT DATEDIFF(MONTH, PE.DateOfJoining, PE.DateOfExit) % 12
                  FROM PfPreviousEmployeeDetails PE
                  WHERE PE.EmployeeId = E.EmployeeId
                  ORDER BY PE.DateOfExit DESC
                  OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY), 0)
             + (DATEDIFF(MONTH, E.DateOfJoining, GETDATE()) % 12), ' Months'
             ) AS TotalExperience



        FROM 
            EmployeeBasicDetailes E
        LEFT JOIN 
            Companies C ON E.CompanyId = C.CompanyId
        LEFT JOIN 
            CompanyBranches CB ON E.CompanyBranchId = CB.CompanyBranchId
        LEFT JOIN 
            Departments D ON E.DepartmentId = D.DepartmentId
        LEFT JOIN 
            Designations DS ON E.DesignationId = DS.DesignationId
        LEFT JOIN 
            EmployeeBasicDetailes M ON E.ManagerId = M.EmployeeId
        LEFT JOIN 
            EmployeeContactDetailes EC ON E.EmployeeId = EC.EmployeeId
        LEFT JOIN 
             EmployeeStatutoryIdentityNos ES ON E.EmployeeId = EC.EmployeeId
	    LEFT JOIN 
            EmployeeEducationDetails EE ON E.EmployeeId = EC.EmployeeId
	    LEFT JOIN 
            PfPreviousEmployeeDetails PE ON E.EmployeeId = EC.EmployeeId
        LEFT JOIN 
            EmployeePersonalDetails EP ON E.EmployeeId = EC.EmployeeId;
        ");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW IF EXISTS EmployeeExtensionReport;");
        }
    }
}
