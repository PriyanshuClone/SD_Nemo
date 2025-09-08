using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeePersonalDetailDto
    {

        public Guid EmployeePersonalDetailsId { get; set; }

        public Guid EmployeeId { get; set; }

        //[ForeignKey(nameof(EmployeeId))]
        //public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public String? EmployeeDob { get; set; }
        public string GenderId { get; set; }
        //public DateTime DtEmployeeDoj { get; set; }
        //public DateTime? DtEmployeeDoe { get; set; }
        public string? MaritalStatus { get; set; }
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }
        public string EmployeeNationality { get; set; } = null!;
        public string? EmployeeBloodGroup { get; set; }
        public string? EmployeePhoto { get; set; }

    }



    public class EmployeePersonalBulkDto
    {
        public List<EmployeePersonalDetailDto> PersonalDetails { get; set; } = new();
    }

}
