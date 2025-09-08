using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeStatutoryIdentityNoDto
    {

        public Guid Id { get; set; }

        public Guid EmployeeId { get; set; }
        public string? EmployeePanno { get; set; }
        public string? TDSRegime { get; set; }

        public string? EmployeePfno { get; set; }
        public string? EmployeeUanno { get; set; }
        public string? EmployeeEsino { get; set; }
        public int Status { get; set; }
    }

    public class EmployeeStatutoryBulkDto
    {
        public List<EmployeeStatutoryIdentityNoDto> StatutoryIdentities { get; set; } = new();
    }

}
