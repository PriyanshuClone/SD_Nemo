using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class SalaryResponse
    {
        public bool IsSuccessSalaryResponse { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
