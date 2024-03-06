using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;

namespace SD.Nemo.BAL.DtoModels
{
    public partial class EmployeePerquisite : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeePerquisiteId")]
        public Guid Id { get; set; }
        public Guid PerquisitesHeadId { get; set; }

        [ForeignKey(nameof(PerquisitesHeadId))]
        public PerquisitesHead TblPerquisitesHead { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public decimal ValueOfPerquisitesAsPerRule { get; set; }
        public decimal AmountRecoveredFromEmployee { get; set; }
        public decimal AmountChargableToTax { get; set; }
        public int Status { get; set; }
        //public string RecordInsertedOn { get; set; }
        //public Guid RecordInsertedBy { get; set; }
        //public string RecordUpdatedOn { get; set; }
        //public Guid? RecordUpdatedBy { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual TblPerquisitesHead GuidPerquisitesHead { get; set; } = null!;
    }
}
