using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeBonusEligibiltyRequestDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public decimal TotalAttendanceDays { get; set; }
        public decimal? FixedSalary { get; set; }
        public decimal BonusRuleLimit { get; set; }
        public int StartYear { get; set; }
        public int StartMonth { get; set; }
        public int? EndYear { get; set; }
        public int? EndMonth { get; set; }

        public Guid BonusRuleId { get; set; }






        //public Guid EmployeeId { get; set; }
        //public string? EmployeeCode { get; set; }
        //public Guid DesignationId { get; set; }
        //public Guid DepartmentId { get; set; }

        //public Department department { get; set; }


        //public string EmployeeFirstName { get; set; } = null!;
        //public string? EmployeeMiddleName { get; set; }
        //public string? EmployeeLastName { get; set; }
        //public DateTime? DateOfJoining { get; set; }

        //public DateTime? DateOfExit { get; set; }
        //public int Status { get; set; }

        //public Guid CompanyId { get; set; }
        //public Guid CompanyBranchId { get; set; }

        //public ICollection<EmployeeAttendanceDto> employeeAttendanceDtos { get; set; }

        //public ICollection<BonusEmployeeCtcRequestDto> bonusEmployeeCtcRequestDtos { get; set; }




    }
}
