using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class UtilityFinancialYearDto
    {
        public Guid UtilityFinancialYearId { get; set; }
        public Guid? CompanyId { get; set; }

        public string FinancialYearStarts { get; set; }
        public string FinancialYearEnds { get; set; }
        public int Status { get; set; }
    }
}
