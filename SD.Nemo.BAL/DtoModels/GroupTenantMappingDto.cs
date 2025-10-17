using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class GroupTenantMappingDto
    {
        public Guid GroupTenantMappingId { get; set; }

        public string Email { get; set; }
        public string? TenantSchema { get; set; }

        public string? GroupTenant { get; set; }
    }
}
