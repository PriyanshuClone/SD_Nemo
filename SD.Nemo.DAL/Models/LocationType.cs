using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class LocationType : BaseClass
    {
        //public MasterLocationType()
        //{
        //    TblMasterLocations = new HashSet<MasterLocation>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("LocationTypeId")]
        public Guid Id { get; set; }
        //public Guid LocationTypeId { get; set; }
        public string LocationTypeName { get; set; } = null!;
      
        public int Status { get; set; }

        //public virtual ICollection<MasterLocation> TblMasterLocations { get; set; }
    }
}
