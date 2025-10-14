using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class NomineeWithContactDto
    {
        public Guid EmployeeNomineeTypeId { get; set; }
        public string NomineeType { get; set; } = null!;

        public List<NomineeContactDto> Contacts { get; set; } = new List<NomineeContactDto>();
    }
    public class NomineeContactDto
    {
        public string PrimaryMobileNo { get; set; } = null!;
        public string? SecondaryMobileNo { get; set; }
        public string? WorkEmailId { get; set; }
        public string? PersonalEmailId { get; set; }
    }
}
