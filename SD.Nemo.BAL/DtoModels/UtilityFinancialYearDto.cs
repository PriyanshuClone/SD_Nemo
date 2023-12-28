using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class UtilityFinancialYearDto
    {
        public Guid Id { get; set; }
        public DateTime FinancialYearStarts { get; set; }
        public DateTime FinancialYearEnds { get; set; }
        public int Status { get; set; }
    }
}
