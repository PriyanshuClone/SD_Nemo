using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyGroupDto
    {

        public Guid Id { get; set; }

        [Required]
        public string CompanyGroupName { get; set; }
        public float RoundedOff { get; set; }


        public int Status { get; set; }


    }
}
