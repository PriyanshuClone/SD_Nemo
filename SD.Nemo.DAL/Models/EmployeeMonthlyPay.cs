using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public  class EmployeeMonthlyPay : BaseClass
    {

       // public partial class EmployeeMonthlyPay    ----------- previous name of this table
        //[System.ComponentModel.DataAnnotations.Key]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeMonthlyPayId")]
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid EmployeeAttendanceId { get; set; }

        //[ForeignKey(nameof(EmployeeAttendanceId))]
        //public EmployeeAttendance EmployeeAttendance { get; set; }
        public Guid GuidEmployeeCtcdetailsId { get; set; }
        public string PayMonth { get; set; } = null!;
        public string? Remarks { get; set; }
    }
}
