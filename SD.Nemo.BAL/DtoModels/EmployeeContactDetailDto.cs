using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeContactDetailDto
    {
        public Guid EmployeeContactDetailsId { get; set; }
        public Guid EmployeeId { get; set; }
        public string Email { get; set; }
        public string? PersonalEmailId { get; set; }
        public string? PrimaryMobileNo { get; set; }
        public string SecondaryMobileNo { get; set; } = null!;
        public string? WorkPhoneNo { get; set; }
        public string? FloorNumber { get; set; }
        public string? SeatingType { get; set; }
        public string ExtensionNo { get; set; }
        public string? Remark { get; set; }

        public int Status { get; set; }

    }


    public class EmployeeContactBulkDto
    {
        public List<EmployeeContactDetailDto> ContactDetails { get; set; } = new();
    }

    public class EmployeeContactDetailUpdateDto
    {
        public Guid EmployeeContactDetailsId { get; set; }
        public Guid EmployeeId { get; set; }
        public string? PersonalEmailId { get; set; }
        public string SecondaryMobileNo { get; set; } = null!;
        public string? WorkPhoneNo { get; set; }
        public string? FloorNumber { get; set; }
        public string? SeatingType { get; set; }
        public string ExtensionNo { get; set; }
        public string? Remark { get; set; }
        public int Status { get; set; }
    }

    public class EmployeeContactBulkUpdateDto
    {
        public List<EmployeeContactDetailUpdateDto> ContactDetails { get; set; } = new();
    }

}
