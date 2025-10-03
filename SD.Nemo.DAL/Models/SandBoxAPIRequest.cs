using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class SandBoxAPIRequest : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("SandBoxAPIRequestID")]
        public Guid SandBoxAPIRequestID { get; set; }
        public DateTime DateTime { get; set; }
        public string Data { get; set; }
    }
}
