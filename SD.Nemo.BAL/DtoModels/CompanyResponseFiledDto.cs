using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyResponseFiledDto
    {
        public Guid CompanyId { get; set; }

        public string CompanyName { get; set; }
        public string CompanyCode { get; set; }

        public string Industry { get; set; }
        public string DateFormat { get; set; }

        public int Status { get; set; }
        public string DateFieldSeperator { get; set; }
        public Guid CompanyGroupId { get; set; }
        public CompanyGroup CompanyGroup { get; set; }

    }
}
