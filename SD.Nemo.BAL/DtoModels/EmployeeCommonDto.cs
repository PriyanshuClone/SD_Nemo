using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeCommonDto
    {


        //EmployeeBaisc.....................x...............................x.............................x...........................x............................x................x

        public Guid EmployeeId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid CompanyBranchId { get; set; }
        public string? EmployeeCode { get; set; }
       
        public Guid DesignationId { get; set; }
        public string? DepartmentName { get; set; }
        public Guid DepartmentId { get; set; }
        public string? DesignationName { get; set; }

        public string? PayCode { get; set; }
        public string? GroupLeader { get; set; }

        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public DateTime? DateOfJoining { get; set; }

        public DateTime? DateOfExit { get; set; }

        public string? PostedInCity { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }

        public string? MinimumWagesCategoryName { get; set; }


        public Guid? ManagerId { get; set; }

        public int Status { get; set; }
        public byte IsOnProbation { get; set; }

        //EmployePersonal Detail.....................x..................x..................x.................x......................x..................x...........................x

        public Guid EmployeePersonalDetailsId { get; set; }

        //public Guid EmployeeId { get; set; }
        public string? EmployeeDob { get; set; }
        public string? GenderId { get; set; }
        public string? MaritalStatus { get; set; }
        //public int Status { get; set; }
        public string? EmployeeNationality { get; set; } = null!;
        public string? EmployeeBloodGroup { get; set; }
        public string? EmployeePhoto { get; set; }

        public List<ItPreviousEmploymentDto> ? itPreviousEmploymentDtos { get; set; }
        public List<EmployeeIdentificationProofDto>? EmployeeIdentificationProof { get; set; }
        public List<EmployeeFamilyDetailDto>? FamilyDetails { get; set; }
        public List<EmployeeContactDetailDto>? Employees { get; set; }
        public List<EmployeeBankDetailDto>? EmployeeBankDetails { get; set; }

        public List<EmployeeStatutoryIdentityNoDto>? EmployeeStatutoryIdentityNos { get; set; }

        public List<EmployeePfDetailDto>? Employeepfdetail { get; set; }

        public List<EmployeeVpfDetailDto>? employeeVpfDetailDtos { get; set; }

        public List<EmployeeEsiDetailRequestDto>? employeeEsiDetailRequestDtos { get; set; }

        public List<PfPreviousEmployeeDetailDto>? pfPreviousEmployeeDetailDtos { get; set; }

        public List<EmployeeNomineeDto>? employeeNomineeDtos { get; set; }

        public List<AddressDTo>? AddressDTos { get; set; }

        public List<EmployeeEducationDetailDto>? employeeEducationDetailDtos { get; set; }
        public List<LocationStoreDto>? locationStoreDtos { get; set; }

        public string? Role { get; set; }

    }

    public class LocationStoreDto
    {
        public string? CountryName { get; set; }
        public string? StateName { get; set; }
        public string? CityName { get; set; }


        public Guid? CountryId { get; set; }
        public Guid? StateId { get; set; }
        public Guid? CityId { get; set; }

    }

    public class AddressDTo 
    {
        public Guid Id { get; set; }

        [Required]
        public Guid EmployeeId { get; set; }
        public string? AddressType { get; set; }

        public string? AddressLine { get; set; }
        public string? PinCode { get; set; }

        public Guid? CountryId { get; set; }

        public Guid? StateId { get; set; }

        public Guid? CityId { get; set; }


    }


    public class commondto
    {
        public Guid EmployeeId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid CompanyBranchId { get; set; }
        public string? EmployeeCode { get; set; }

        public Guid DesignationId { get; set; }
        public string? DepartmentName { get; set; }
        public Guid DepartmentId { get; set; }
        public string? DesignationName { get; set; }

        public string? PayCode { get; set; }
        public string? GroupLeader { get; set; }

        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public DateTime? DateOfJoining { get; set; }

        public DateTime? DateOfExit { get; set; }

        public string? PostedInCity { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }

        public string? MinimumWagesCategoryName { get; set; }


        public Guid? ManagerId { get; set; }

        public int Status { get; set; }

        //EmployePersonal Detail.....................x..................x..................x.................x......................x..................x...........................x

        public Guid EmployeePersonalDetailsId { get; set; }

        //public Guid EmployeeId { get; set; }
        public string? EmployeeDob { get; set; }
        public string? GenderId { get; set; }
        public string? MaritalStatus { get; set; }
        //public int Status { get; set; }
        public string? EmployeeNationality { get; set; } = null!;
        public string? EmployeeBloodGroup { get; set; }
        public string? EmployeePhoto { get; set; }
    }
}
