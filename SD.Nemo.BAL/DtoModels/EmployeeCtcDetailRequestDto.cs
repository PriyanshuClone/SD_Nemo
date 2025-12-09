using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeCtcDetailRequestDto
    {
        [Key]
        public Guid EmployeeCtcDetailId { get; set; }
        public Guid EmployeeCtcId { get; set; }
        public Guid PayHeadId { get; set; }
        public string? PayHeadDisplayName { get; set; }
        public string? PayHeadGroupName { get; set; }
        public string? PayHeadType { get; set; }

        public decimal Value { get; set; }
        public decimal CtcAmount { get; set; }  // Annual CTC amount (same as Value)
        public decimal? SalaryAmount { get; set; }  // Monthly salary amount based on attendance
        public int Status { get; set; }
    }
}
