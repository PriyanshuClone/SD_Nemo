using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class MenuMasterDto
    {
        public Guid MenuID { get; set; }

        public string MenuName { get; set; }
        public string MenuDisplayName { get; set; }
        public string MenuType { get; set; }

        public string MenuHeader { get; set; }
        public string MenuSubheader { get; set; }

        public string Remarks { get; set; }

        public int Status { get; set; }
    }
}
