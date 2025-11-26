using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class MenuMasterFieldDto
    {
        public Guid MenuID { get; set; }

        public int? SrNo { get; set; }

        public string MenuName { get; set; }
        public string MenuDisplayName { get; set; }
        public string MenuPath { get; set; }
        public string Remarks { get; set; }
        public Guid? MenuParentId { get; set; }
        public virtual MenuMaster MenuParent { get; set; }

        public int Status { get; set; }
    }
}
