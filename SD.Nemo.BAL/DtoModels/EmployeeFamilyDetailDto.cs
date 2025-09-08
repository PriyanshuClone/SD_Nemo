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
    public class EmployeeFamilyDetailDto
    {
        public Guid EmployeeFamilyId { get; set; }

        [Required]
        public string MemberName { get; set; } = null!;
        public string MemberRelation { get; set; } = null!;
        public DateTime? MemberDob { get; set; }

        public Guid EmployeeId { get; set; }

       
        public int Status { get; set; }

    }


    public class EmployeeFamilyBulkDto
    {
       
        public List<EmployeeFamilyDetailDto> FamilyDetails { get; set; } = new();
    }

}
