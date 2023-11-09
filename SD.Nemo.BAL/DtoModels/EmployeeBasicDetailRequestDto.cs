using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeBasicDetailRequestDto
    {
        public Guid GuidEmployeeId { get; set; }
        public string? TEmployeeCode { get; set; }
        public Guid? GuidUserId { get; set; }
        public int NDesignationId { get; set; }
        public string TEmployeeFirstName { get; set; } = null!;
        public string? TEmployeeMiddleName { get; set; }
        public string? TEmployeeLastName { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
        public Guid GuidCompanyId { get; set; }

    }
}
