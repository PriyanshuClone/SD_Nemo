using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeNomineeCommonDto
    {
    

        // employee nominee type table................x..................x.....................x.............................x

        public Guid EmployeeNomineeTypeId { get; set; }
        public string NomineeType { get; set; } = null!;



        // employee nominee table................x..................x.....................x.............................x
        public Guid EmployeeNomineeId { get; set; }
        public Guid EmployeeFamilyId { get; set; }
        public Guid EmployeeId { get; set; }
        //public Guid EmployeeNomineeTypeId { get; set; }
        public decimal NomineePercentOfShare { get; set; }



    }
}
