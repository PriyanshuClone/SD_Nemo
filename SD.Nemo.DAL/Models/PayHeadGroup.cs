using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    [Index(nameof(PayHeadGroupName), IsUnique = true)]
    public class PayHeadGroup : BaseClass 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PayHeadGroupId")]
        public Guid PayHeadGroupId { get; set; }
        public int? SerialNumber { get; set; }

        [Required]
        //[MaxLength(100, ErrorMessage = "Length must be less then 100 characters")]
        [Column("PayHeadGroupName")]
        public string PayHeadGroupName { get; set; }

        public Decimal RoundedOff  { get; set; }

        public string EffectiveDate { get; set; }
        public int Status { get; set; }
        public virtual ICollection<PayHeadGroupMapping> PayHeadGroupMappings { get; set; }

    }
}
