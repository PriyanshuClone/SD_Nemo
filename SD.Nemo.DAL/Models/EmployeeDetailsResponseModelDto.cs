using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeDetailsResponseModelDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationName { get; set; }
        public decimal TotalAttendanceDays { get; set; }
        public decimal? FixedSalary { get; set; }

        public Guid CompanyBranchID { get; set; }

        public Guid? DepartmentId { get; set; }
       
        public Guid? DesignationId { get; set; }
      
    }
}
