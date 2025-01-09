using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SD_Nemo_API.Data;

namespace SD.Nemo.BAL.DtoModels
{
    public class MinimumWagesDto
    {
        public Guid Id { get; set; }

        public string MinWages { get; set; }

        public string EffectiveDate { get; set; }

        public Guid LocationId { get; set; }

      
        public Guid MinimumWagesCategoryId { get; set; }

        public int Status { get; set; }




    }
}
