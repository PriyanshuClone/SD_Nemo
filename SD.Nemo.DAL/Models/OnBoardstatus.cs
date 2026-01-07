using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json.Serialization;

namespace SD.Nemo.DAL.Models
{
    public class OnBoardstatus
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BoardId")]
        public Guid BoardId { get; set; }
        public string Email { get; set; }  
        public string Status { get; set; } = "Pending";
        [JsonPropertyName("invitationdate")]
        public DateTime? InvitationDate { get; set; }

    }

    public class OnBoardStatusDto
    {
        public Guid BoardId { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }   
        public string Status { get; set; }
        [JsonPropertyName("invitationdate")]
        public DateTime? InvitationDate { get; set; }
    }

}

