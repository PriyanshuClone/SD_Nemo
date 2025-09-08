using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeEducationDetailDto
    {
        public Guid EmployeeEducationDetailsId { get; set; }
        public Guid? EmployeeId { get; set; }

        //[ForeignKey(nameof(EmployeeId))]
        //public EmployeeBasicDetail EmployeeBasicDetail { get; set; }
        public string? EmployeeQualification { get; set; }
        public int? EmployeeYearOfPassing { get; set; }
        public string? EmployeeBoardOrUniversity { get; set; }
        public decimal? EmployeePercentageSecured { get; set; }
        public decimal? EmployeeCgpasecured { get; set; }
        public string? EmployeeCertificateImage { get; set; }
        public string? EmployeeMarksheetImage { get; set; }
        public int Status { get; set; }
    }

    public class EmployeeEducationBulkDto
    {
        public List<EmployeeEducationDetailDto> EducationDetails { get; set; } = new();
    }

}
