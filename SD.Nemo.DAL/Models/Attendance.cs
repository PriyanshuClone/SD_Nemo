using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class Attendance : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("AttendanceId")]
        public Guid Id { get; set; }
        public int Status { get; set; }
        public string RecordInsertedOn { get; set; }
        public Guid RecordInsertedBy { get; set; }
        public string RecordUpdatedOn { get; set; }
        public Guid RecordUpdatedBy { get; set; }
    }
}
