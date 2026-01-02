using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeePersonalDetailFieldDto
    {
        public Guid EmployeePersonalDetailsId { get; set; }


        public String? EmployeeDob { get; set; }
        public string GenderId { get; set; }
       
        public string? MaritalStatus { get; set; }
        public int Status { get; set; }
        public string EmployeeNationality { get; set; } = null!;
        public string? EmployeeBloodGroup { get; set; }
        public string? EmployeePhoto { get; set; }
        public Guid EmployeeId { get; set; }
        
        public EmployeeBasicDetailSimpleDto? EmployeeBasicDetail { get; set; }

    }

    public class EmployeeBasicDetailSimpleDto
    {
        public Guid EmployeeId { get; set; }
        public string? GroupLeader { get; set; }
        public string? EmployeeCode { get; set; }
        public string? CompanyName { get; set; }
        public Guid DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public Guid DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public DateTime? DateOfExit { get; set; }
        public string? PostedInCity { get; set; }
        public int Status { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }
        public Guid? ManagerId { get; set; }
        public Guid CompanyId { get; set; }
        public string? CompanyBranchName { get; set; }
        public Guid CompanyBranchId { get; set; }
        public string? AadharNo { get; set; }
        public string? PanNo { get; set; }
        public string? ManagerName { get; set; }
        public string? AddressLine { get; set; }
        public string? CityName { get; set; }
        public string? StateName { get; set; }
        public string? CountryName { get; set; }
        
        public List<EmployeeBankDetailSimpleDto>? EmployeeBankDetails { get; set; }
        public List<AddressDetailSimpleDto>? AddressDetails { get; set; }
        public List<EmployeeContactDetailSimpleDto>? EmployeeContactDetails { get; set; }
        public List<EmployeeStatutoryIdentityNoSimpleDto>? EmployeeStatutoryIdentityNos { get; set; }
    }

    public class EmployeeBankDetailSimpleDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid? BankMasterId { get; set; }
        public string? BankName { get; set; }
        public string AccountNumber { get; set; } = null!;
        public string Ifsccode { get; set; } = null!;
        public string? MicrCode { get; set; }
        public string AccountHolderName { get; set; } = null!;
        public string? BranchName { get; set; }
        public string? BranchAddress { get; set; }
        public string? Bank { get; set; }
        public string AccountType { get; set; } = null!;
        public string? IBANNumber { get; set; }
        public string Status { get; set; } = null!;
        public string? PaymentType { get; set; }
        public string? CancelledCheque { get; set; }
    }

    public class AddressDetailSimpleDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string? AddressType { get; set; }
        public string? AddressLine { get; set; }
        public string? PinCode { get; set; }
        public Guid? CountryId { get; set; }
        public string? CountryName { get; set; }
        public Guid? StateId { get; set; }
        public string? StateName { get; set; }
        public Guid? CityId { get; set; }
        public string? CityName { get; set; }
        public int Status { get; set; }
    }

    public class EmployeeContactDetailSimpleDto
    {
        public Guid EmployeeContactDetailsId { get; set; }
        public Guid EmployeeId { get; set; }
        public string Email { get; set; } = null!;
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string? SecondaryMobileNo { get; set; }
        public string? WorkPhoneNo { get; set; }
        public string? FloorNumber { get; set; }
        public string? SeatingType { get; set; }
        public string? ExtensionNo { get; set; }
        public string? Remark { get; set; }
        public int Status { get; set; }
    }

    public class EmployeeStatutoryIdentityNoSimpleDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string? EmployeePanno { get; set; }
        public string? TDSRegime { get; set; }
        public string? EmployeePfno { get; set; }
        public string? EmployeeUanno { get; set; }
        public string? EmployeeEsino { get; set; }
        public int Status { get; set; }
    }
}
