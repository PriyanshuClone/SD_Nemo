using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD_Nemo_API.Data
{
    public partial class TblMasterLocation
    {
        public TblMasterLocation()
        {
            InverseGuidParentLocation = new HashSet<TblMasterLocation>();
            TblLabourWelfares = new HashSet<TblLabourWelfare>();
        }

        [Key]
        public Guid GuidLocationId { get; set; }
        public int NLocationType { get; set; }
        public Guid? GuidParentLocationId { get; set; }
        public string TLocationName { get; set; } = null!;
        public string? TPinCode { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }
        public int NStatus { get; set; }

        public virtual TblMasterLocation? GuidParentLocation { get; set; }
        public virtual TblMasterLocationType NLocationTypeNavigation { get; set; } = null!;
        public virtual ICollection<TblMasterLocation> InverseGuidParentLocation { get; set; }
        public virtual ICollection<TblLabourWelfare> TblLabourWelfares { get; set; }
    }
}
