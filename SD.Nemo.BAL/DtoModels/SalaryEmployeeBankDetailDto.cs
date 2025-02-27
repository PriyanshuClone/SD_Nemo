using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryEmployeeBankDetailDto
    {
        public Guid Id { get; set; }
        public string AccountNumber { get; set; }
        public string Ifsccode { get; set; } = null!;
        public string AccountHolderName { get; set; } = null!;
        public string BranchName { get; set; } = null!;

        public string IBANNumber { get; set; }
        public string Status { get; set; } = null!;

    }
}
