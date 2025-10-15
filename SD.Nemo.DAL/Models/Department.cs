using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    [Index(nameof(DepartmentName), IsUnique = true)]
    public partial class Department : BaseClass
    {
        //public TblDepartment()
        //{
        //    TblEmployeeBasicDetails = new HashSet<EmployeeBasicDetail>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("DepartmentId")]
        public Guid DepartmentId { get; set; }
        [Column("DepartmentName")]
        public string DepartmentName { get; set; } = null!;
        public string DepartmentCode { get; set; }
        public string? Description { get; set; }
        public int Status { get; set; }
        //public DateTime RecordInsertedOn { get; set; }
        //public Guid GuidRecordInsertedBy { get; set; }
        //public DateTime? DtRecordUpdatedOn { get; set; }
        //public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual ICollection<EmployeeBasicDetail> TblEmployeeBasicDetails { get; set; }
    }
}
