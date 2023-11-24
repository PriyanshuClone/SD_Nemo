using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeBasicDetailRequestDto
    {
        public Guid Id { get; set; }
        public string? EmployeeCode { get; set; }
        //public Guid? GuidUserId { get; set; }
        public int DesignationId { get; set; }
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public int Status { get; set; }
        //public DateTime DtRecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }
        public Guid CompanyId { get; set; }

        //[ForeignKey(nameof(CompanyId))]
        //public Company Company { get; set; }


    }
}
