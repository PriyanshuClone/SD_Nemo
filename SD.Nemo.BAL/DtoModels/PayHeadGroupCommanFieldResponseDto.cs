using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadGroupCommanFieldResponseDto
    {
        public Guid PayHeadGroupMappingId { get; set; }
        public Guid PayHeadGroupId { get; set; }
        public PayHeadGroup PayHeadGroup { get; set; }

        public Guid CompanyBranchId { get; set; }
        public CompanyBranch CompanyBranch { get; set; }

        public int Status { get; set; }
    }
}
