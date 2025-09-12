using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeNomineeReportDto
    {

        public Guid EmployeeNomineeId { get; set; }
        public decimal NomineePercentOfShare { get; set; }
        public Guid EmployeeFamilyId { get; set; }
        public EmployeeFamilyDetail EmployeeFamilyDetail { get; set; }
        public Guid EmployeeNomineeTypeId { get; set; }

        public EmployeeNomineeType EmployeeNomineeType { get; set; }
        public Guid EmployeeId { get; set; }
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }    

    }

    public class EmployeeNomineeReportsDto
    {

        public Guid EmployeeNomineeId { get; set; }
        public decimal NomineePercentOfShare { get; set; }
   

        public Guid EmployeeNomineeTypeId { get; set; }
        public string NomineeType { get; set; } = null!;

        public Guid EmployeeId { get; set; }

        public string? EmployeeCode { get; set; }
        public string? EmployeeFirstName { get; set; }
        public string? EmployeeLastName { get; set; }

        public Guid EmployeeFamilyId { get; set; }
        public string MemberName { get; set; } = null!;
        public string MemberRelation { get; set; } = null!;
        public DateTime? MemberDob { get; set; }

    }




}
