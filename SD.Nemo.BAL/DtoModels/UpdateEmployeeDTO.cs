using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class UpdateEmployeeDTO
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeFirstName { get; set; }
        public string EmployeeLastName { get; set; }

        public Guid EmployeecontactId { get; set; }
        public string Email { get; set; }
        public string PrimaryMobileNo { get; set; }

        public Guid EmployeePersonalDetailsId { get; set; }

        public string? EmployeePhoto { get; set; }

        public Guid CityId { get; set; }
        public Guid StateId { get; set; }
        public Guid CountryId { get; set; }

        public Guid AddressId { get; set; }

        public string AddressLine { get; set; }
        public string PinCode { get; set; }

        //public string City { get; set; }
        //  public string Country { get; set; }
        // public string State { get; set; }

    }

    public class EmployeeFamilyUpdatedDTO
    {
        public Guid EmployeeId { get; set; }
        public Guid employeefamilyid { get; set; }
        public string MemberName { get; set; }
        public string MemberRelation { get; set; }
        public Guid employeefamilcontactid { get; set; }
        public string? MemberEmailId { get; set; }
        public string? MemberPhoneNo { get; set; }

    }
}
