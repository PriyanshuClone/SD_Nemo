using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeSelfDTO
    {
        public Guid employeeId { get; set; }
        public string EmployeeFirstName { get; set; }
        public string EmployeeLastName { get; set; }
        public string Email { get; set; }
        public string PrimaryMobileNo { get; set; }
        public string AddressLine { get; set; }
        public string PinCode { get; set; }


        public Guid? CityId { get; set; }
        public Guid? StateId { get; set; }
        public Guid? CountryId { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string State { get; set; }

        public string MemberName { get; set; } = null!;
        public string MemberRelation { get; set; } = null!;

        public string? MemberEmailId { get; set; }
        public string? MemberPhoneNo { get; set; }

        public string? EmployeePhoto { get; set; }

        public Guid EmployeePersonalDetailsId { get; set; }

        public Guid EmployeeContactDetailsId { get; set; }

        public Guid AddressId { get; set; }

        public Guid EmployeeFamilyId { get; set; }

        public Guid  contctfamilyId { get; set; }



    }
}
