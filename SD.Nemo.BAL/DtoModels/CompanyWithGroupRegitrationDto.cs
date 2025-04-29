using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyWithGroupRegitrationDto
    {
        public Guid Id { get; set; }

        public string CompanyGroupName { get; set; }

        public string? Email { get; set; }


        //public int Status { get; set; }


        public Guid CompanyId { get; set; }


        public string CompanyName { get; set; }

        public string CompanyCode { get; set; }

        public string? TenantSchema { get; set; }

      

        public string Industry { get; set; }
        public string DateFormat { get; set; }

        public string DateFieldSeperator { get; set; }

        [MaxLength(10)]
        public string TimeFormat { get; set; }

        [MaxLength(20)]
        public string TimeDisplayFormat { get; set; }

        [MaxLength(100)]
        public string Timezone { get; set; }

        public bool AdjustForDST { get; set; }
        public int Status { get; set; }

    }
}
