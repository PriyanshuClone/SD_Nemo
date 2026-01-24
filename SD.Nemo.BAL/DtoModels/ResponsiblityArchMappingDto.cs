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
        public Guid ResponsiblityArchMappingID { get; set; }
        public List<string> BranchNames { get; set; } = new();
        public List<string> DepartmentNames { get; set; } = new();
        public List<string> DesignationNames { get; set; } = new();

        public int Status { get; set; }
    }
}
