using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeResponsblityMappingDto
    {
        public Guid EmployeeResponsblityMappingID { get; set; }

        public Guid? ResponsiblityArchMappingId { get; set; }

        public string? Email { get; set; }

    }
}
