using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ProfessionalTaxDto
    {
        public Guid Id { get; set; }

        public Guid CompanyBranchId { get; set; }

     
        public string ProfessionalTaxState { get; set; } = null!;
        public string ProfessionalTaxDeductionCycle { get; set; } = null!;
        public int Status { get; set; }
    }
}
