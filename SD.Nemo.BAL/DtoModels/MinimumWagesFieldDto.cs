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
    public class MinimumWagesFieldDto
    {
        public Guid Id { get; set; }

        public string MinWages { get; set; }

        public string EffectiveDate { get; set; }

        public Guid LocationId { get; set; }

        public Location location { get; set; }

        public Guid MinimumWagesCategoryId { get; set; }

        public MinimumWagesCategory minimumWagesCategory { get; set; }

        public int Status { get; set; }

    }
}
