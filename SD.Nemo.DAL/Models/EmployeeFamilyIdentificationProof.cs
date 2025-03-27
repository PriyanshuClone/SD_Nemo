using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeFamilyIdentificationProof : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EmployeeFamilyIdentificationProofId")]
        public Guid EmployeeFamilyIdentificationProofId { get; set; }

        public Guid EmployeeFamilyId { get; set; }

        [ForeignKey(nameof(EmployeeFamilyId))]
        public EmployeeFamilyDetail EmployeeFamilyDetail { get; set; }
        public string? EmployeeFamilyIdentificationType { get; set; } = null!;
        public string? EmployeeFamilyIdentificationNo { get; set; } = null!;
        public string? EmployeeFamilyIdentificationProofImage { get; set; }
        public int? Status { get; set; }
    }
}
