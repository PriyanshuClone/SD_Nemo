using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblMasterLocationType
    {
        public TblMasterLocationType()
        {
            TblMasterLocations = new HashSet<TblMasterLocation>();
        }

        [Key]
        public int NLocationTypeId { get; set; }
        public string TLocationTypeName { get; set; } = null!;
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
        public int NStatus { get; set; }

        public virtual ICollection<TblMasterLocation> TblMasterLocations { get; set; }
    }
}
