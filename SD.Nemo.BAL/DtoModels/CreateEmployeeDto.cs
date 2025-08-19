using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CreateEmployeeDto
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

        public string MinimumWagesCategoryName { get; set; }


        public Guid? ManagerId { get; set; }

        public int Status { get; set; }

        //EmployePersonal Detail.....................x..................x..................x.................x......................x..................x...........................x

        public Guid EmployeePersonalDetailsId { get; set; }

        //public Guid EmployeeId { get; set; }
        public string? EmployeeDob { get; set; }
        public string GenderId { get; set; }
        public string? MaritalStatus { get; set; }
        //public int Status { get; set; }
        public string EmployeeNationality { get; set; } = null!;
        public string? EmployeeBloodGroup { get; set; }
        public string? EmployeePhoto { get; set; }
    }
}
