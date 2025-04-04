using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeDocumentImagesDto
    {
        public Guid EmployeeId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public List<string?> EmployeeMarksheetImages { get; set; }
        public List<string?> EmployeeQualification { get; set; }
        public List<string?> EmployeeIdentificationImages { get; set; }

        public List<string?> EmployeeIdentificationType { get; set; } = null!;

        public List<string?>? EmployeeFamilyIdentificationType { get; set; } = null!;
        public List<string?>? EmployeeFamilyIdentificationProofImage { get; set; }

    }
}
