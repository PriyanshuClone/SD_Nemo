using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;

namespace SD_Nemo_API.Data
{
    public partial class TblAddress : BaseClass
    {
        public int LocationMappingId { get; set; }
        public int LocationId { get; set; }
        public int IdentificationId { get; set; }
        public int? CoId { get; set; }
        public int? EmpId { get; set; }
        public int? EmpFamilyId { get; set; }
        public string? TAddressType { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
    }
}
