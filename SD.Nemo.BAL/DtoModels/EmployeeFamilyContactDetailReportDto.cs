using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeFamilyContactDetailReportDto
    {
        public Guid EmployeeFamilyId { get; set; }

        public string MemberName { get; set; } = null!;
        public string MemberRelation { get; set; } = null!;
       
        public Guid EmployeeId { get; set; }

        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public int Status { get; set; }

        public ICollection<EmployeeContactDetailsFamilyDto> EmployeeContactDetailsFamilyDtos { get; set; }



    }
    public class EmployeeFamilyContactDetailReportsDto
    {
        public Guid EmployeeFamilyId { get; set; }

        public string MemberName { get; set; } = null!;
        public string MemberRelation { get; set; } = null!;

        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeFirstName { get; set; }
        public string? EmployeeLastName { get; set; }
        public int Status { get; set; }

        public ICollection<EmployeeContactDetailsFamilyDto> EmployeeContactDetailsFamilyDtos { get; set; }


    }


}
