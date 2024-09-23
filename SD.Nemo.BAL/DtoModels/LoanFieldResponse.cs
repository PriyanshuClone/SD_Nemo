using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LoanFieldResponse
    {
        public Guid LoanId { get; set; }
        public string? LoanName { get; set; }
        public string? InterestType { get; set; }

        public decimal? InterestRate { get; set; }
        //[Precision(18, 2)]
        public decimal? PerquisitesRate { get; set; }
        public Guid PayHeadId { get; set; }
        public PayHead PayHead { get; set; }
        public int Status { get; set; }
    }
}
