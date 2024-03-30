using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeePersonalDetailFieldDto
    {
        public Guid EmployeePersonalDetailsId { get; set; }


        public String? EmployeeDob { get; set; }
        public string GenderId { get; set; }
       
        public string? MaritalStatus { get; set; }
        public int Status { get; set; }
        public string EmployeeNationality { get; set; } = null!;
        public string? EmployeeBloodGroup { get; set; }
        public string? EmployeePhoto { get; set; }
        public Guid EmployeeId { get; set; }
        public EmployeeBasicDetail EmployeeBasicDetail { get; set; }

    }
}
