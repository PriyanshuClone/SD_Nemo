using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeBasicDetailRequestDto
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? Group { get; set; }

        public Guid DesignationId { get; set; }
        public Designation Designation { get; set; }
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; }

        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public DateTime? DateOfJoining { get; set; }

        public DateTime? DateOfExit { get; set; }
        public int Status { get; set; }
        
        public Guid CompanyId { get; set; }
        public Guid CompanyBranchId { get; set; }
        public Guid? MinimumWagesCategoryId { get; set; }
        public byte IsOnProbation { get; set; }

        public int? BiometricCode { get; set; }


    }

    public class EmployeeBasicBulkDto
    {
        public List<EmployeeBasicDetailRequestDto> BasicDetails { get; set; } = new();
    }

}
