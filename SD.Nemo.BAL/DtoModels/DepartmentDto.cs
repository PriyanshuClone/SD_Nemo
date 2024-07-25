using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class DepartmentDto
    {
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
        public string DepartmentCode { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
    }
}
