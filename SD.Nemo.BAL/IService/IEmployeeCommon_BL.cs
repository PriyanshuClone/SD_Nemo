using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IEmployeeCommon_BL
    {

        Task<EmployeeCommonResponse> CreateEmployeeCommon(EmployeeUploadDto UserForEmployeeCommon);
        Task<List<EmployeePersonalDetailFieldDto>> EmployeeBasicDetailAndPersonalListAsync();

        //Task<EmployeeCommonResponse> PostEmployeeBulkInsertion(EmployeeCommonDto UserForEmployeeCommon);

        Task<EmployeeContactDetailResponseDto> CreateEmployeeContactDetail(EmployeeContactDetailDto UserForEmployeeContactDetail);

        Task<List<EmployeeFamilyDetail>> BulkInsertFamilyDetails(List<EmployeeFamilyBulkDto> employeeFamilies);

        Task<List<EmployeePersonalDetail>> BulkInsertPersonalDetails(List<EmployeePersonalBulkDto> personalList);

        Task<List<EmployeeContactDetail>> BulkInsertContactDetails(List<EmployeeContactBulkDto> contacts);
        Task<List<EmployeeContactDetail>> BulkUpdateContactDetails(List<EmployeeContactBulkUpdateDto> contacts);

        Task<List<EmployeeBasicDetail>> BulkInsertBasicDetails(List<EmployeeBasicBulkDto> basicList);
        Task<List<EmployeeCommonDto>> PostEmployeeBulkInsertion(List<EmployeeCommonDto> employeeList);

        Task<List<EmployeeContactDetailsFamily>> BulkInsertContactFamilyDetails(List<EmployeeContactFamilyBulkDto> contactList);

        Task<List<EmployeeBankDetail>> BulkInsertBankDetails(List<EmployeeBankBulkDto> bankList);

        Task<List<EmployeeEducationDetail>> BulkInsertEducationDetails(List<EmployeeEducationBulkDto> educationList);

        Task<List<EmployeeIdentificationProof>> BulkInsertIdentificationProofs(List<EmployeeIdentificationBulkDto> identificationList);

        Task<List<EmployeeStatutoryIdentityNo>> BulkInsertStatutoryIdentities(List<EmployeeStatutoryBulkDto> statutoryList);

        Task<List<PfPreviousEmployeeDetail>> BulkInsertPfPreviousEmployeeDetails(List<PfPreviousEmployeeBulkDto> bulkDtos);

        Task<List<AddressDetail>> BulkInsertAddressDetails(List<AddressDetailBulkDto> addressBulkDtos);

        Task<List<EmployeeNominee>> BulkInsertNominees(List<EmployeeNomineeBulkDto> nomineeBulkDtos);

        Task<List<ItPreviousEmployment>> BulkInsertItPreviousEmployments(List<ItPreviousEmploymentBulkDto> previousEmployments);

        Task<List<EmployeePfDetail>> BulkInsertEmployeePfDetails(EmployeePfbulkDetailDto employeePfBulkDetailDto);

        Task<List<EmployeeVpfDetail>> BulkInsertEmployeeVpfDetails(EmployeebulkVpfDetailDto employeeVpfBulkDetailDto);

        Task<List<EmployeeEsiDetail>> BulkInsertEmployeeEsiDetails(Employeeesibulkdetails employeeEsiBulkDetailDto);
        Task<List<EmployeedataDto>> GetAllEmployeeReportsAsync(Guid? companyBranchId = null);

        Task<List<EmployeeSelectResponseDto>> GetAllEmployeeBankAndStatutoryAsync();

        Task<List<string>> GetEmployeeColumnNamesAsync();
    }
}
