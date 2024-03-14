using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class Location : BaseClass
    {
        //public MasterLocation()
        //{
        //    InverseGuidParentLocation = new HashSet<MasterLocation>();
        //    TblLabourWelfares = new HashSet<LabourWelfare>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("LocationId")]
        public Guid Id { get; set; }
        //public Guid LocationId { get; set; }
        //public int LocationType { get; set; }
        public Guid? ParentLocationId { get; set; }
        public string LocationName { get; set; } = null!;
        public string? PinCode { get; set; }
        public Guid LocationTypeId { get; set; }

        [ForeignKey(nameof(LocationTypeId))]
        public LocationType LocationType { get; set; }


        public int Status { get; set; }

        //public virtual MasterLocation? GuidParentLocation { get; set; }
        //public virtual TblMasterLocationType NLocationTypeNavigation { get; set; } = null!;
        //public virtual ICollection<MasterLocation> InverseGuidParentLocation { get; set; }
        //public virtual ICollection<LabourWelfare> TblLabourWelfares { get; set; }
    }
}
