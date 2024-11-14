using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
   public  class MenuRoleMappingDto
   {
        public Guid MenuRoleMappingId { get; set; }
        public Guid MenuID { get; set; }
        public Guid RoleID { get; set; }

    }
}
