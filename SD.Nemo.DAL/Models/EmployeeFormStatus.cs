using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeFormStatus
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid EmployeeId { get; set; }   

        [Required]
        public Guid BoardId { get; set; }     

        [Required]
        public string FormName { get; set; }  

        [Required]
        public string Status { get; set; } = "Pending"; 

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }

      
        [ForeignKey("BoardId")]
        public OnBoardstatus OnBoardstatus { get; set; }
    }

}
