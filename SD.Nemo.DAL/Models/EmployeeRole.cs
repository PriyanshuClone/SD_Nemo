using SD.Nemo.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeRole : BaseClass
    {
        //[Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[Column("Id")]
        //public int Id { get; set; }
        public string Email { get; set; }

        [ForeignKey(nameof(Email))]
        public virtual Employee Employee { get; set; }
        public Guid RoleID { get; set; }

        [ForeignKey(nameof(RoleID))]
        public virtual Role Role { get; set; }
    }
}
