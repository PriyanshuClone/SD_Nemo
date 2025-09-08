using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeIdentificationProofDto
    {
        public Guid EmployeeIdentificationProofId { get; set; }

        public Guid EmployeeId { get; set; }

        //[ForeignKey(nameof(EmployeeId))]
        //public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string EmployeeIdentificationType { get; set; } = null!;
        public string EmployeeIdentificationNo { get; set; } = null!;
        public string? EmployeeIdentificationProofImage { get; set; }
        public int Status { get; set; }
    }
    public class EmployeeIdentificationBulkDto
    {
        public List<EmployeeIdentificationProofDto> IdentificationProofs { get; set; } = new();
    }

}
