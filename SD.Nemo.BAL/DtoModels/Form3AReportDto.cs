using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class Form3AReportDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; }

        public List<FamilyMembersDTO> FamilyDetails { get; set; }

        public string PFNumber { get; set; }
        public string UANNumber { get; set; }

        public Guid CompanyBranchId { get; set; }
        public string CompanyBranchName { get; set; }

        public string SalaryMonth { get; set; }
        public decimal TotalSalaryAmount { get; set; }
        public List<SalaryDetailDTO> SalaryDetails { get; set; }


    }

    public class SalaryDetailDTO
    {
        public Guid SalaryDetailId { get; set; }
        public decimal Amount { get; set; }
        public Guid PayHeadId { get; set; }
        public string PayHeadName { get; set; }
        public string PayHeadDisplayName { get; set; }
        public string PayHeadFrequency { get; set; }
        public string PayHeadType { get; set; }
        public string EligibilityMaxSalaryLimit { get; set; }
        public string EligibilityMinSalaryLimit { get; set; }
        public string MinSalaryAmt { get; set; }
        public string MaxSalaryAmt { get; set; }
        public string PayHeadMaxAmount { get; set; }
        public string IsIncludeInCTC { get; set; }
        public string IsOverrideAtCompanyLevel { get; set; }
        public string PayHeadMaxSalaryAmountAsPerCompany { get; set; }
        public string IsOverrideAtEmployeeLevel { get; set; }
        public string PayHeadMaxSalaryAmountEmployee { get; set; }

        public List<PayHeadDetailDTO> PayHeadDetails { get; set; }
    }

    public class FamilyMembersDTO
    {
        public string MemberName { get; set; }
        public string Relation { get; set; }
    }


    public class PayHeadDetailDTO
    {
        public Guid PayHeadDetailId { get; set; }
        public string CalculationType { get; set; } = null!;
        public string PayHeadValue { get; set; } = null!;
    }
}

