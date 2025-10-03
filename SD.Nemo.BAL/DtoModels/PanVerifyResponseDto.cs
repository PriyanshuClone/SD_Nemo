using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PanVerifyResponseDto
    {
        public int code { get; set; }
        public long timestamp { get; set; }
        public object data { get; set; } // or strongly-typed nested object if you prefer
        public string transaction_id { get; set; }
    }
}
