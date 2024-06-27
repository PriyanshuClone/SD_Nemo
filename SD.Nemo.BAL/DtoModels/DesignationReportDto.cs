using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class DesignationReportDto
    {
        public Guid Id { get; set; }
        public string DesignationName { get; set; } = null!;
    }
}
