using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeBasicDetailFieldResponseDto
    {
        public Guid EmployeeId { get; set; }
        public string? GroupLeader { get; set; }

        public string? EmployeeCode { get; set; }
        public string? PayCode { get; set; }
        public string CompanyName { get; set; }
        public Guid DesignationId { get; set; }
        public Guid DepartmentId { get; set; }
       
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public DateTime? DateOfExit { get; set; }
        public string? PostedInCity { get; set; }
        public int Status { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }

        public Guid? ManagerId { get; set; }

        public virtual EmployeeBasicDetail Manager { get; set; }
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
        public Guid CompanyBranchId { get; set; }
        public CompanyBranch CompanyBranch { get; set; }





    }
}
