using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD.Nemo.DAL.Models;

namespace SD_Nemo_API.Data
{
    public partial class EmployeeNomineeType : BaseClass
    {
        //public TblEmployeeNomineeType()
        //{
        //    TblEmployeeNominees = new HashSet<TblEmployeeNominee>();
        //}

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[Column("EmployeeNomineeTypeId")]
        public Guid EmployeeNomineeTypeId { get; set; }
        public string NomineeType { get; set; } = null!;

        //public virtual ICollection<TblEmployeeNominee> TblEmployeeNominees { get; set; }
    }
}
