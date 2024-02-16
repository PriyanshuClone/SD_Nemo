using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyTaxDeductorDto
    {
        public Guid Id { get; set; }
        public string TaxDeductorName { get; set; } = null!;
        public string TaxDeductorFatherName { get; set; } = null!;
        public string? TaxDeductorDesignation { get; set; }
        public string? TaxDeductorMobileNo { get; set; }
        public string? TaxDeductorEmailId { get; set; }
        //public Guid? GuidDeductorEmployeeId { get; set; }
        public Guid CompanyBranchId { get; set; }

        public int Status { get; set; }
    }
}
