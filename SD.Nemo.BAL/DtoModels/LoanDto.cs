using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LoanDto
    {
        public Guid Id { get; set; }
        public string? LoanName { get; set; }
        //[Precision(18, 2)]
        public decimal? PerquisitesRate { get; set; }
        public int Status { get; set; }
    }
}
