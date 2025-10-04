using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeContactDetailReportDto
    {
        public Guid Id { get; set; }
      
        public Guid? AddressId { get; set; }
        public string? WorkEmailId { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string SecondaryMobileNo { get; set; } = null!;
        public string? WorkPhoneNo { get; set; }
        public int ExtensionNo { get; set; }
        public Guid EmployeeId { get; set; }
        public EmployeeBasicDetail employeeBasicDetail { get; set; }
        public int Status { get; set; }
    }

    public class EmployeeContactDetailReportsDto
    {
        public Guid Id { get; set; }
        public Guid? AddressId { get; set; }
        public string? WorkEmailId { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string SecondaryMobileNo { get; set; } = null!;
        public string? WorkPhoneNo { get; set; }
        public string? ExtensionNo { get; set; }
        public Guid EmployeeId { get; set; }
        public int Status { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeFirstName { get; set; }
        public string? EmployeeLastName { get; set; }

        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }

    }

}
