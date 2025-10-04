using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class PFAndESIReportVIEW : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
       CREATE VIEW PFAndESIReport AS
    SELECT 
    S.SalaryID,
    E.EmployeeId,
    E.EmployeeCode,
    E.PayCode,
    CONCAT(
        E.EmployeeFirstName, ' ',
        ISNULL(E.EmployeeMiddleName + ' ', ''), 
        E.EmployeeLastName
    ) AS EmployeeName,
    C.CompanyName AS CompanyName, 
	CB.CompanyBranchName As BranchName,
	D.DepartmentName,
    DS.DesignationName,
    ES.EmployeePanno AS PAN,
	ES.EmployeeUanno AS UAN,
	ES.EmployeePfno AS PF,
	ES.EmployeeEsino AS ESI,
    CSI.CompanyPfNo AS CompanyPFNo, 
    CSI.CompanyEsiNo AS CompanyEsiNo, 
    S.Month As SalaryMonth,
	S.SalaryYear As SalaryYear,
    S.MonthlySalaryAmount,
 

	(SELECT Top (1) SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'Basic'
    ) AS Basic_Amount,
 

    CASE 
        WHEN 
            (SELECT EPD.EmployeeContributionCalculate 
             FROM EmployeePfDetails EPD 
             WHERE EPD.EmployeeId = E.EmployeeId) = 'Full' 
        THEN 
            (SELECT SD.Amount 
             FROM SalaryDetails SD
             JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
             WHERE SD.SalaryID = S.SalaryID 
               AND PH.PayHeadName = 'Basic')
        WHEN 
            (SELECT EPD.EmployeeContributionCalculate 
             FROM EmployeePfDetails EPD 
             WHERE EPD.EmployeeId = E.EmployeeId) = 'Max'
        THEN 
            CASE 
                WHEN 
                    (SELECT SD.Amount 
                     FROM SalaryDetails SD
                     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
                     WHERE SD.SalaryID = S.SalaryID 
                       AND PH.PayHeadName = 'Basic') > 15000 
                THEN 15000
                ELSE 
                    (SELECT SD.Amount 
                     FROM SalaryDetails SD
                     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
                     WHERE SD.SalaryID = S.SalaryID 
                       AND PH.PayHeadName = 'Basic')
            END
        ELSE NULL
    END AS EPF_Wages,

        (SELECT Top (1) EA.AbsentDays 
         FROM EmployeeAttendances EA
         WHERE EA.EmployeeId = E.EmployeeId
         AND EA.AttendanceYear = S.SalaryYear
         AND EA.AttendanceMonth = S.Month
        ) AS NCP_Days,


    (SELECT Top (1) EA.TotalDaysPayable
     FROM EmployeeAttendances EA
     WHERE EA.EmployeeId = E.EmployeeId
       AND EA.AttendanceYear = S.SalaryYear
       AND EA.AttendanceMonth = S.Month
      ) AS TotalDaysPayable,

	(SELECT Top (1) SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'PF_EE'
    ) AS PF_EE_Amount,
	(SELECT Top (1) SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'PF_ER'
    ) AS PF_ER_Amount,
	(SELECT Top (1) SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'EPS'
    ) AS EPS_Amount,
	(SELECT Top (1) SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'PF_Admin'
    ) AS PF_Admin,
	(SELECT Top (1) SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'EDLI'
    ) AS EDLI_Amount,
	(SELECT Top (1) SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'VPF'
    ) AS VPF_Amount,
	  (
         (SELECT SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'VPF') 
         +
        (SELECT SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'PF_EE') 
        +
        (SELECT SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'PF_ER')
    ) AS TotalPFContribution,
	(SELECT SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'ESI_EE'
    ) AS ESI_EE,
	(SELECT SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'ESI_ER'
    ) AS ESI_ER,
	(
	(SELECT SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'ESI_EE' ) 
	+
	(SELECT SD.Amount 
     FROM SalaryDetails SD
     JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
     WHERE SD.SalaryID = S.SalaryID 
       AND PH.PayHeadName = 'ESI_ER' ) 
	) AS TotalESIContribution

 
FROM 
    Salaries S
LEFT JOIN 
    EmployeeBasicDetailes E ON S.EmployeeId = E.EmployeeId
LEFT JOIN 
    CompanyBranches CB ON S.BranchId = CB.CompanyBranchId
LEFT JOIN 
    Companies C ON CB.CompanyId = C.CompanyId 
LEFT JOIN 
    EmployeeStatutoryIdentityNos ES ON E.EmployeeId = ES.EmployeeId
LEFT JOIN 
    Departments D ON E.DepartmentId = D.DepartmentId
LEFT JOIN 
    Designations DS ON E.DesignationId = DS.DesignationId
LEFT JOIN 
    CompanyStatutoryIdentities CSI ON CB.CompanyBranchId = CSI.CompanyBranchId
        ");



        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW IF EXISTS PFAndESIReport;");
        }
    }
}
