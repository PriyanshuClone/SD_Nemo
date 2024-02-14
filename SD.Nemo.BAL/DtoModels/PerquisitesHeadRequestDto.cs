using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PerquisitesHeadRequestDto
    {
        public Guid GuidPerquisitesHeadId { get; set; }
        public string TPerquisitesHeadName { get; set; } = null!;
        public string? TPerquisitesDisplayName { get; set; }
        public int NStatus { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
    }
}
