using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ResponsiblityMasterDto
    {
        public Guid ResponsiblityMasterID { get; set; }

        public string ResponsiblityName { get; set; }
        public string ResponsiblityDisplayName { get; set; }
        public string Remark { get; set; }
        public int Status { get; set; }
    }
}
