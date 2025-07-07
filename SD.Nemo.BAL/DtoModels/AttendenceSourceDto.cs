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

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Type is required.")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        public string Location { get; set; }

        public Guid BranchId { get; set; }
        public int Status { get; set; }
    }

    public class AttendenceSourcesDto
    {
        public Guid SourceID { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }


        [Required(ErrorMessage = "Type is required.")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        public string Location { get; set; }

        public Guid BranchId { get; set; }
        public string BranchName { get; set; }
        public int Status { get; set; }
    }



}
