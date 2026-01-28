using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeEsiDetailRequestDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeEsiEffectiveDate { get; set; }
        public bool IncludeEsiEmployerContributionInCtcOverruleCompanyValue { get; set; }
        public bool Applicable { get; set; }
    }


    public class Employeeesibulkdetails
    {
        public List<EmployeeEsiDetailRequestDto> esiDetailRequestDtos { get; set; }
    }

}