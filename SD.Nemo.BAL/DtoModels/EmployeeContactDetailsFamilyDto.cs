using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeContactDetailsFamilyDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeFamilyId { get; set; }

        //[ForeignKey(nameof(EmployeeFamilyId))]
        //public EmployeeFamilyDetail EmployeeFamilyDetail { get; set; }
        public string? WorkEmailId { get; set; }
        public string? PersonalEmailId { get; set; }
        public string PrimaryMobileNo { get; set; } = null!;
        public string? SecondaryMobileNo { get; set; }
        public string? WorkPhoneNo { get; set; }
        public int Status { get; set; }
    }
}
