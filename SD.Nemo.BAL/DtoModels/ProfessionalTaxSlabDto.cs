using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ProfessionalTaxSlabDto
    {
        public Guid Id { get; set; }
        //public Guid ProfessionalTaxSlabId { get; set; }
        public Guid ProfessionalTaxId { get; set; }

      
        public string ProfessionalTaxSlabFrequency { get; set; } = null!;
        public string ProfessioanlTaxGrossSalarySlab { get; set; } = null!;
        public string ProfessionalTaxBasisFixedOrPercent { get; set; } = null!;
        public decimal? ProfessionalTaxAmount { get; set; }
        public decimal? ProfessionalTaxPercent { get; set; }
        public int Status { get; set; }
    }
}
