//using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeLeavesTaken : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeLeavesTakenId")]
        public Guid Id { get; set; }
        public int NoOfLeavesTaken { get; set; }
        public string DateOfLeave { get; set; }

        //public virtual EmployeeAllowedLeaf GuidEmployeeAllowedLeaves { get; set; } = null!;
    }
}
