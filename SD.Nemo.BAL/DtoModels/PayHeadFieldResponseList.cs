using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadFieldResponseList
    {
        public Guid PayHeadCalculationId { get; set; }
        public string CalculationType { get; set; } = null!;
        public string PayHeadValue { get; set; } = null!;
        public Guid? PayHeadId { get; set; }
        public PayHead PayHead { get; set; }
        public Guid PayHeadDetailId { get; set; }
        public PayHeadDetail PayHeadDetail { get; set; }
        public Guid? CustomFormulaId { get; set; }
        public CustomFormula CustomFormula { get; set; }
        public int Status { get; set; }





        //public Guid PayHeadCalculationId { get; set; }
        //public string CalculationType { get; set; } = null!;
        //public string PayHeadValue { get; set; } = null!;

        //public Guid CustomFormulaId { get; set; }
        //public CustomFormula CustomFormula { get; set; }
        //public Guid PayHeadDetailId { get; set; }
        //public PayHeadDetail PayHeadDetail { get; set; }
        //public Guid PayHeadId { get; set; }
        //public PayHead PayHead { get; set; }


        //public int Status { get; set; }
    }
}
