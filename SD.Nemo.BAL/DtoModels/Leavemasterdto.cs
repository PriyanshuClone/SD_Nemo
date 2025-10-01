using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class Leavemasterdto
    {
        public Guid LeavetypeId { get; set; }
        public Guid EmployeeId { get; set; }
        public string LeavetypeName { get; set; }
        public Guid BranchId { get; set; }

        public string Description { get; set; }
        public int PaidLeave { get; set; }

        public int Carryforward { get; set; }
        public bool? Encashable { get; set; }

        public int Status { get; set; }
    }

    public class Leavemastersdto
    {
        public Guid LeavetypeId { get; set; }
        public Guid EmployeeId { get; set; }
        public string LeavetypeName { get; set; }
        public Guid BranchId { get; set; }
        public string BranchName { get; set; }
        public string Description { get; set; }
        public int PaidLeave { get; set; }
        public int Carryforward { get; set; }
        public bool? Encashable { get; set; }
        public int Status { get; set; }
    }
}
