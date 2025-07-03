using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ReimburshmentLimitsDto
    {
        public Guid ReimburshmentLimitsId { get; set; }

        public int? LimitAmmount { get; set; }

        //public Guid DesignationId { get; set; }

        public List<Guid> DesignationId { get; set; }
        public Guid ReimburshmentMasterId { get; set; }
   
        public int? Status { get; set; }
     
    }

    public class ReimburshmentLimitsupdateDto
    {
        public Guid ReimburshmentLimitsId { get; set; }

        public int? LimitAmmount { get; set; }

        public Guid DesignationId { get; set; }

        public Guid ReimburshmentMasterId { get; set; }

        public int? Status { get; set; }

    }

}
