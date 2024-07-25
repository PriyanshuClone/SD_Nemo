using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeColumnReportDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public Guid DepartmentId { get; set; }


        //designation
        public Guid DesignationId { get; set; }
       
        public Designation Designation { get; set; }

        //contactDetail

        public Guid EmployeeContactDetailsId { get; set; }
        public Guid? AddressId { get; set; }
        
        [Required]
        public string? WorkEmailId { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string SecondaryMobileNo { get; set; } = null!;
        public string? WorkPhoneNo { get; set; }
        public int ExtensionNo { get; set; }
        public int Status { get; set; }
    }
}
