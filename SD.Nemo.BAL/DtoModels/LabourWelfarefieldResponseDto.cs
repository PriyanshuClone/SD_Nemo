using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class LabourWelfarefieldResponseDto
    {

        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public  Company Company { get; set; }
        public Guid CompanyBranchId { get; set; }
        public  CompanyBranch CompanyBranch { get; set; }
        //public Guid GuidLocationId { get; set; }
        public decimal LabourWelfareEmployeeContribution { get; set; }
        public decimal LabourWelfareEmployerContribution { get; set; }
        public string LabourWelfareDeductionCycle { get; set; } = null!;
        public string LabourWelfareStatus { get; set; } = null!;
        public int Status { get; set; }

    }
}
