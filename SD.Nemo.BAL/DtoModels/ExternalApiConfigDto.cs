using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ExternalApiConfigDto
    {
        public Guid ExternalApiConfigID { get; set; }

        [Required]
        public string Name { get; set; } 

        [Required]
        public string BaseUrl { get; set; } 
        [Required]
        public string ApiKey { get; set; } 

        [Required]
        public string ApiSecret { get; set; } 

        [Required]
        public string ApiVersion { get; set; }

        public bool IsSandbox { get; set; }

        public int Status { get; set; }
    }
}
