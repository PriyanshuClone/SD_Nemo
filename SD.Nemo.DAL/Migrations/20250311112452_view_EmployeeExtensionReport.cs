using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class view_EmployeeExtensionReport : Migration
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
            M.EmployeeId AS ManagerId,
            M.EmployeeCode AS ManagerCode,
            CONCAT(
                M.EmployeeFirstName, ' ',
                ISNULL(M.EmployeeMiddleName + ' ', ''), 
                M.EmployeeLastName
            ) AS ManagerName,

            -- Father's Name from EmployeeFamilyDetails table
            (SELECT TOP 1 EF.MemberName 
            FROM EmployeeFamilyDetailes EF
            WHERE EF.EmployeeId = E.EmployeeId
            AND EF.MemberName = 'Father'
            AND EF.Status = 1) AS FatherName,

            -- Father's Mobile Number from EmployeeFamilyContactDetailes table
            (SELECT TOP 1 EFC.PrimaryMobileNo
            FROM EmployeeFamilyDetailes EF
            INNER JOIN EmployeeFamilyContactDetailes EFC ON EF.EmployeeFamilyId = EFC.EmployeeFamilyId
            WHERE EF.EmployeeId = E.EmployeeId
            AND EF.MemberName = 'Father'
            AND EF.Status = 1
            AND EFC.Status = 1
            AND EF.EmployeeFamilyId = EFC.EmployeeFamilyId) AS FatherMobileNo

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
            EmployeePersonalDetails EP ON E.EmployeeId = EC.EmployeeId;
        ");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW IF EXISTS vw_EmployeeExtensionReport;");

        }
    }
}
