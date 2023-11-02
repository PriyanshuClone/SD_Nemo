using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanyRequestDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid guidCompanyId { get; set; }
        public string TCompanyName { get; set; } 
        public string? TIndustry { get; set; }
        public string? TDateFormat { get; set; }
        public int NStatus { get; set; }
        public string TDateFieldSeperator { get; set; } 


    }
}
