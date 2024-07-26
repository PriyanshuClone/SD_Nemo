using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SD.Nemo.DAL.Migrations
{
    public partial class DataEmployeeReport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
          CREATE VIEW dbo.EmployeeReport AS
          SELECT
            e.EmployeeId,
            e.EmployeeCode,
            e.EmployeeFirstName,
            e.EmployeeMiddleName,
            e.EmployeeLastName,
            e.Status AS EmployeeStatus,
            e.DepartmentId,
            e.DesignationId,
            e.CompanyId,
            e.CompanyBranchId,
            ep.EmployeeDob,
            ep.GenderId,
            ep.MaritalStatus,
            ep.Status AS PersonalStatus,
            ep.EmployeeNationality,
            ep.EmployeeBloodGroup,
            ep.EmployeePhoto,
            eb.AccountNumber,
            eb.Ifsccode,
            eb.MicrCode,
            eb.AccountHolderName,
            eb.BranchName,
            eb.BranchAddress,
            eb.Bank,
            eb.AccountType,
            eb.Status AS BankStatus,
            eb.PaymentType,
            eb.CancelledCheque,
            ec.WorkEmailId,
            ec.PersonalEmailId,
            ec.PrimaryMobileNo,
            ec.SecondaryMobileNo,
            ec.WorkPhoneNo,
            ec.ExtensionNo,
            ec.Status AS ContactStatus,
            ee.EmployeeQualification,
            ee.EmployeeYearOfPassing,
            ee.EmployeeBoardOrUniversity,
            ee.EmployeePercentageSecured,
            ee.EmployeeCgpasecured,
            ee.EmployeeCertificateImage,
            ee.EmployeeMarksheetImage,
            ee.Status AS EducationStatus,
            ef.MemberName,
            ef.MemberRelation,
            ef.Status AS FamilyStatus,
            ei.EmployeeIdentificationType,
            ei.EmployeeIdentificationNo,
            ei.EmployeeIdentificationProofImage,
            ei.Status AS IdentificationStatus,
            en.EmployeeNomineeId,
            en.EmployeeNomineeTypeId,
            en.NomineePercentOfShare
            FROM EmployeeBasicDetailes e
             LEFT JOIN EmployeePersonalDetails ep ON e.EmployeeId = ep.EmployeeId
             LEFT JOIN EmployeeBankDetailes eb ON e.EmployeeId = eb.EmployeeId
             LEFT JOIN EmployeeContactDetailes ec ON e.EmployeeId = ec.EmployeeId
             LEFT JOIN EmployeeEducationDetails ee ON e.EmployeeId = ee.EmployeeId
             LEFT JOIN EmployeeFamilyDetailes ef ON e.EmployeeId = ef.EmployeeId
             LEFT JOIN EmployeeIdentificationProofs ei ON e.EmployeeId = ei.EmployeeId
             LEFT JOIN EmployeeNominees en ON e.EmployeeId = en.EmployeeId;
          ");


        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW dbo.EmployeeReport");

        }
    }
}
