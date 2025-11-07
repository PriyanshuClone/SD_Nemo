using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IResponsblity_DL
    {
        Task<ResponsiblityMaster> CreateResponsblity(ResponsiblityMaster bonusParameter);
        List<ResponsiblityMaster> ResponsblityList();
        Task<ResponsiblityMaster> ResponsblityById(Guid ResponsiblityMasterID);

        Task<ResponsiblityMaster> ResponsblityUpdate(ResponsiblityMaster bonusParameter);

        Task<bool> DeleteResponsblity(Guid ResponsiblityMasterID);

        //..................................x......................................x.........................................x....................................................x................................x
        Task<ResponsiblityArchMapping> CreateResponsiblityArchMapping(ResponsiblityArchMapping bonusParameter);
        List<ResponsiblityArchMapping> ResponsiblityArchMappingList();
        Task<ResponsiblityArchMapping> ResponsiblityArchMappingById(Guid ResponsiblityArchMappingID);

        Task<ResponsiblityArchMapping> ResponsiblityArchMappingUpdate(ResponsiblityArchMapping bonusParameter);

        Task<bool> DeleteResponsiblityArchMapping(Guid ResponsiblityArchMappingID);

        //..................................x......................................x.........................................x....................................................x................................x
        Task<EmployeeResponsblityMapping> CreateEmployeeResponsblityMapping(EmployeeResponsblityMapping bonusParameter);
        List<EmployeeResponsblityMapping> EmployeeResponsblityMappingList();
        Task<EmployeeResponsblityMapping> EmployeeResponsblityMappingById(Guid EmployeeResponsblityMappingID);

        Task<EmployeeResponsblityMapping> EmployeeResponsblityMappingUpdate(EmployeeResponsblityMapping bonusParameter);

        Task<bool> DeleteEmployeeResponsblityMapping(Guid EmployeeResponsblityMappingID);


    }
}