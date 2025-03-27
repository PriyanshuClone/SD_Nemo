using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class PayHeadCalculation: BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadCalculationId")]
        public Guid PayHeadCalculationId { get; set; }
       


        public Guid? PayHeadId { get; set; }

        //[ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }

        public Guid PayHeadDetailId { get; set; }

        [ForeignKey(nameof(PayHeadDetailId))]
        public PayHeadDetail PayHeadDetail { get; set; }

       
        public int Status { get; set; }


    }
}
