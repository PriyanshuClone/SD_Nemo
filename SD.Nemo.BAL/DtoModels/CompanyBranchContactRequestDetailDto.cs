using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyBranchContactRequestDetailDto
    {       
        public Guid Id { get; set; }
        public string ContactPerson { get; set; }
        public string PrimaryEmailId { get; set; }
        public string SecondaryEmailId { get; set; }
        public string PrimaryMobileNo { get; set; }
        public string SecondaryMobileNo { get; set; }
        public int Status { get; set; }
        public Guid? CompanyBranchId { get; set; }
       // public virtual CompanyBrachRequestDto CompanyBrachRequestDto { get; set; }


    }



}

