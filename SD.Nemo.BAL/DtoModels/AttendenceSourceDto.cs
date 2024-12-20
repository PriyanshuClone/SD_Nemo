using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class AttendenceSourceDto
    {
        public Guid SourceID { get; set; }

        [Required]
        public string Name { get; set; }


        [Required]
        public string Type { get; set; }

        [Required]
        public string Location { get; set; }
    }
}
