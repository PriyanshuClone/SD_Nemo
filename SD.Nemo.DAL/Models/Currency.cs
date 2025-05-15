using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class Currency : BaseClass
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CurrencyId")]
        public Guid Id { get; set; }

       
        public string CurrencyName { get; set; }

        public string CurrencySymbol { get; set; }

      
        public int Status { get; set; }




    }
}
