using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Models
{
    public class CompanyBiometricCheckDto
    {
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string BiometricUrl { get; set; }
    }
}
