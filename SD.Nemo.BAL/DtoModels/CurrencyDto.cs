using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CurrencyDto
    {
        public Guid Id { get; set; }


        public string CurrencyName { get; set; }

        public string CurrencySymbol { get; set; }


        public int Status { get; set; }
    }
}
