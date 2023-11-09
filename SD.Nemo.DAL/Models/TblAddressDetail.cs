using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class TblAddressDetail
    {
        public Guid guidAddressId { get; set; }

        public string TAddressName { get; set; }
        public Guid guidLocationId { get; set; }
        public String TAddressLine1 { get; set; }
        public String TAddressLine2 { get; set; }
        public String TAddressLine3 { get; set; }
        public String TPincCode { get; set; }


    }
}
