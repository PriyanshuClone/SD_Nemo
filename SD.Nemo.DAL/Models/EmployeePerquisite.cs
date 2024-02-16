using SD.Nemo.DAL.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.BAL.DtoModels
namespace SD_Nemo_API.Data
{
    public partial class EmployeePerquisite : BaseClass
    {
        [Key]
        public Guid GuidPerquisitesCalculationId { get; set; }
        public Guid GuidPerquisitesHeadId { get; set; }

        [ForeignKey(nameof(GuidPerquisitesHeadId))]
        public PerquisitesHead TblPerquisitesHead { get; set; }
        public Guid EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public decimal? DValueOfPerquisitesAsPerRule { get; set; }
        public decimal? DAmountRecoveredFromEmployee { get; set; }
        public decimal? DAmountChargableToTax { get; set; }
        public int NStatus { get; set; }
        public DateTime DtRecordInsertedOn { get; set; }
        public Guid GuidRecordInsertedBy { get; set; }
        public DateTime? DtRecordUpdatedOn { get; set; }
        public Guid? GuidRecordUpdatedBy { get; set; }

        //public virtual EmployeeBasicDetail GuidEmployee { get; set; } = null!;
        //public virtual TblPerquisitesHead GuidPerquisitesHead { get; set; } = null!;
    }
}
