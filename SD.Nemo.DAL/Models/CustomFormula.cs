using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class CustomFormula: BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CustomFormulaId")]
        public Guid CustomFormulaId { get; set; }

        public string CustomFormulaName { get; set; }
        public int Status { get; set; }
    }
}
