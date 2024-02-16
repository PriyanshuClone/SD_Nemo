using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeNominee : BaseClass
    {
        [Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[Column("EmployeeNomineeId")]
        public Guid EmployeeNomineeId { get; set; }

        public Guid EmployeeFamilyId { get; set; }
        [ForeignKey(nameof(EmployeeFamilyId))]
        public EmployeeFamilyDetail EmployeeFamilyDetail { get; set; }

        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

        public Guid EmployeeNomineeTypeId { get; set; }

        [ForeignKey(nameof(EmployeeNomineeTypeId))]
        public EmployeeNomineeType EmployeeNomineeType { get; set; }
        public decimal NomineePercentOfShare { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual EmployeeFamilyDetail GuidEmployeeFamilyDetail { get; set; } = null!;
        //public virtual TblEmployeeNomineeType GuidEmployeeNomineeType { get; set; } = null!;
    }
}
