using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeFamilyDetailDto
    {
        public Guid EmployeeFamilyId { get; set; }
        public string MemberName { get; set; } = null!;
        public string MemberRelation { get; set; } = null!;
        public DateTime? DtMemberDob { get; set; }
        public bool Nominee { get; set; }
        public Guid EmployeeId { get; set; }

        //[ForeignKey(nameof(EmployeeId))]
        //public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public int Status { get; set; }

    }
}
