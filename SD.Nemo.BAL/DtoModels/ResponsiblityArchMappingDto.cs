using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ResponsiblityArchMappingDto
    {
        public Guid? ResponsibilityArchMappingID { get; set; }
        //public Guid? ResponsiblityMasterID { get; set; }
        public List<string> BranchNames { get; set; } = new();
        public List<string> DepartmentNames { get; set; } = new();
        public List<string> DesignationNames { get; set; } = new();

        public Guid? ResponsiblityMasterID { get; set; }
        public string? ResponsibilityName { get; set; }
        public string? EmployeeName { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? BranchName { get; set; }

        public int Status { get; set; }
    }
}
