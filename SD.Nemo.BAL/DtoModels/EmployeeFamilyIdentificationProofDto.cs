using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeFamilyIdentificationProofDto
    {
        public Guid EmployeeFamilyIdentificationProofId { get; set; }

        public Guid EmployeeFamilyId { get; set; }
        public string? EmployeeFamilyIdentificationType { get; set; } = null!;
        public string? EmployeeFamilyIdentificationNo { get; set; } = null!;
        public string? EmployeeFamilyIdentificationProofImage { get; set; }
        public int? Status { get; set; }
    }
}
