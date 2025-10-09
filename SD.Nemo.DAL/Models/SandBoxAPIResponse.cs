using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.DAL.Models
{
    public class SandBoxAPIResponse : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("SandBoxAPIResponseID")]
        public Guid SandBoxAPIResponseID { get; set; }
        public int Code { get; set; }
        public long Timestamp { get; set; }
        public string Data { get; set; }
        public string Transaction_ID { get; set; }
        public Guid SandBoxAPIRequestID { get; set; }
        [ForeignKey(nameof(SandBoxAPIRequestID))]
        public SandBoxAPIRequest sandBoxAPIRequest { get; set; }
    }
}
