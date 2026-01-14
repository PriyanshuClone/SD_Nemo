
using System;
using System.Collections.Generic;

namespace SD.Nemo.DAL.Models
{
    public class ActiveEmployeeIdsDto
    {
        public Guid EmployeeId { get; set; }
        public Guid? EmployeeCtcId { get; set; }
        public List<Guid>? EmployeeCtcDetailIds { get; set; }
        public Guid? EmployeeStatutoryIdentityNoId { get; set; }
    }
}
