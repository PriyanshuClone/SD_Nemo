using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class MinimumWagesCategoryDto
    {
        public Guid Id { get; set; }

        [Required]
     
        public string MinimumWagesCategoryName { get; set; }
        public string? Description { get; set; }

        public int Status { get; set; }

    }
}
