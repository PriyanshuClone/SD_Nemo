using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeSelectResponseDto
    {
   
            public Guid EmployeeId { get; set; }
            public string? EmployeeCode { get; set; }

            public List<EmployeeBankDetailDtos>? EmployeeBankDetails { get; set; }
            public List<EmployeeStatutoryIdentityNoDtos>? EmployeeStatutoryIdentityNos { get; set; }
        }

        public class EmployeeBankDetailDtos
        {
            public string AccountNumber { get; set; }
            public string Ifsccode { get; set; }
            public string AccountHolderName { get; set; }
            public string BranchName { get; set; } = null!;
            public string? BranchAddress { get; set; }
            public string? Bank { get; set; }
           public string AccountType { get; set; } = null!;
           public string? MicrCode { get; set; }
          public string? IBANNumber { get; set; }


    }

    public class EmployeeStatutoryIdentityNoDtos
        {
            public string EmployeePanno { get; set; }
            public string EmployeePfno { get; set; }
            public string EmployeeUanno { get; set; }
            public string EmployeeEsino { get; set; }
        }
    }
