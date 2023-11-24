using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class AddressDetailRequestDto
    {
        public Guid Id { get; set; }

        public string AddressName { get; set; }
        public Guid guidLocationId { get; set; }
        public String AddressLine1 { get; set; }
        public String AddressLine2 { get; set; }
        public String AddressLine3 { get; set; }
        public String PincCode { get; set; }
    }
}
