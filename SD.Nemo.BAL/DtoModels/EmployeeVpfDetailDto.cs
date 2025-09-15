using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeVpfDetailDto
    {

        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }

        public string EmployeeVpfEffectiveDate { get; set; }
        public string EmployeeVpfFixedOrPercent { get; set; } = null!;
        public decimal? EmployeeVpfAmount { get; set; }
        public decimal? EmployeeVpfPercent { get; set; }

    }

    public class EmployeebulkVpfDetailDto
    {
        public List<EmployeeVpfDetailDto> EmployeevPfDetailDtos { get; set; } = new();
    }
}
