using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IResponsblity_BL
    {

        Task<ResponsiblityResponseDto> CreateResponsblity(ResponsiblityMasterDto obj_ResponsiblityMasterDto);

        List<ResponsiblityMasterDto> ResponsblityList();

        Task<ResponsiblityMasterDto> ResponsblityById(Guid ResponsiblityMasterID);

        Task<ResponsiblityResponseDto> ResponsblityUpdate(ResponsiblityMasterDto obj_ResponsiblityMasterDto);

        Task<bool> DeleteResponsblity(Guid ResponsiblityMasterID);


        //....................x..................................x......................................x........................................x...............................
        Task<ResponsiblityResponseDto> CreateResponsiblityArchMapping(ResponsiblityArchMappingDto obj_ResponsiblityMasterDto);

        List<ResponsiblityArchMappingDto> ResponsiblityArchMappingList();

        Task<ResponsiblityArchMappingDto> ResponsiblityArchMappingById(Guid ResponsiblityArchMappingID);

        Task<ResponsiblityResponseDto> ResponsiblityArchMappingUpdate(ResponsiblityArchMappingDto obj_ResponsiblityMasterDto);

        Task<bool> DeleteResponsiblityArchMapping(Guid ResponsiblityArchMappingID);

        //....................x..................................x......................................x........................................x...............................
        Task<ResponsiblityResponseDto> CreateEmployeeResponsblityMapping(EmployeeResponsblityMappingDto obj_ResponsiblityMasterDto);

        List<EmployeeResponsblityMappingDto> EmployeeResponsblityMappingList();

        Task<EmployeeResponsblityMappingDto> EmployeeResponsblityMappingById(Guid EmployeeResponsblityMappingID);

        Task<ResponsiblityResponseDto> EmployeeResponsblityMappingUpdate(EmployeeResponsblityMappingDto obj_ResponsiblityMasterDto);

        Task<bool> DeleteEmployeeResponsblityMapping(Guid EmployeeResponsblityMappingID);

    }
}
