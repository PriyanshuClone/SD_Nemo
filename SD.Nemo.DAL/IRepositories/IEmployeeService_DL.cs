using Microsoft.EntityFrameworkCore.Storage;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IEmployeeService_DL
    {
        Task<IDbContextTransaction> BeginTransactionAsync();
       //Employee common..............x....................x.....................x.................x......................................x.......................x.............x
        Task<EmployeeBasicDetail> CreateEmployeeCommon(EmployeeBasicDetail tblEmployeeBasicDetail);

        Task<EmployeePersonalDetail> CreateEmployeeCommon(EmployeePersonalDetail tblEmployeePersonalDetail);

        Task<List<EmployeePersonalDetail>> BulkInsertPersonalDetails(List<EmployeePersonalDetail> personalEntities);
        Task<Dictionary<string, Guid>> ResolveAndCreateDepartments(List<string> departmentNames);
        Task<Dictionary<string, Guid>> ResolveAndCreateDesignations(List<string> designationNames);
        Task<Dictionary<string, Guid>> ResolveAndCreateMinimumWages(List<string> wageNames);

        Task<Dictionary<string, Guid>> ResolveAndCreateLocations(List<string> names, int locationTypeId, Dictionary<string, Guid>? parentDict = null);
        Task<List<Guid>> ValidateLocationIdsExist(List<Guid> locationIds);

        Task<List<EmployeeBasicDetail>> BulkInsertEmployeeBasicsAsync(List<EmployeeBasicDetail> basics);
        Task BulkInsertEmployeePersonalsAsync(List<EmployeePersonalDetail> personals);
        Task BulkInsertEmployeeContactsAsync(List<EmployeeContactDetail> contacts);
        Task<List<EmployeeSelectResponseDto>> GetAllEmployeeBankAndStatutoryAsync();

        Task<List<EmployeePersonalDetail>> EmployeeBasicDetailAndPersonalListAsync();

        Task<List<string>> GetAllEmployeeColumnNamesAsync();
        Task<List<string>> GetAllEmployeeEmailsAsync();
        Task<List<EmployeeCodeName>> GetEmployeeNamesWithCodesAsync();

        Task CreateEmployeeContacts(List<EmployeeContactDetail> contacts);

        Task<List<EmployeeContactDetail>> BulkInsertContactDetails(List<EmployeeContactDetail> contacts);
        Task<List<EmployeeContactDetail>> BulkUpdateContactDetails(List<EmployeeContactDetail> contacts);
        Task InsertTenantEmployee(Employee identityEmployee, string tenantSchema);
        //Employee..................x...................x.................x...........................x.............................x.....................x......................x


        Task<EmployeeBasicDetail> CreateEmployeeBasicDetail(EmployeeBasicDetail tblEmployeeBasicDetail);

        Task<List<EmployeeBasicDetail>> BulkInsertBasicDetails(List<EmployeeBasicDetail> basics);
        Task<List<EmployeeBasicDetail>> EmployeeBasicDetailList(Guid? companyBranchId = null);
        Task<List<EmployeeBasicDetailRequestDto>> GetProjectedEmployeeBasicDetailListAsync(Guid? companyBranchId = null);

        Task<EmployeeBasicDetail> EmployeeBasicDetailById(Guid GuidEmployeeId);

        Task<EmployeeBasicDetail> EmployeeBasicDetailUpdate(EmployeeBasicDetail tblEmployeeBasicDetail);

        Task<EmployeePersonalDetail> EmployeeBasicDetailUpdate(EmployeePersonalDetail tblEmployeePersonalDetail);

        Task<bool> DeleteEmployeeBasicDetail(Guid GuidEmployeeId);




        //// Employe Contact Detail.................x......x...........x..............x......x.........x..



        Task<EmployeeContactDetail> CreateEmployeeContactDetail(EmployeeContactDetail tblEmployeeContactDetail);

        Task<int?> GetRetentionYearsAsync(string tableName);
        Task<DataRetentionSetting> GetRetentionSettingAsync(string tableName);
        Task<List<EmployeeContactDetail>> GetOldEmployeeContactsAsync(DateTime cutoffDate);
        Task AddHistoryRecordsAsync(List<Hist_EmployeeContactDetailes> historyData);
        void RemoveOldContacts(List<EmployeeContactDetail> oldContacts);

        Task SaveChangesAsync();

        Task AddOrUpdateRetentionSettingAsync(string tableName, int years);

        List<EmployeeContactDetail> EmployeeContactDetailList();

        Task<EmployeeContactDetail> EmployeeContactDetailById(Guid GuidEmployeeContactDetailsId);

        Task<EmployeeContactDetail> EmployeeContactDetailUpdate(EmployeeContactDetail tblEmployeeContactDetail);

        Task<bool> DeleteEmployeeContactDetail(Guid GuidEmployeeContactDetailsId);

        List<EmployeeContactDetail> EmployeeContactDetailListByEmployeeId(Guid EmployeeId);


        //// Employe Family Contact Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeContactDetailsFamily> CreateEmployeeFamilyContactDetail(EmployeeContactDetailsFamily tblEmployeeFamilyDetail);

        Task<List<EmployeeContactDetailsFamily>> BulkInsertContactFamilyDetails(List<EmployeeContactDetailsFamily> contactFamilies);
        List<EmployeeContactDetailsFamily> EmployeeFamilyContactDetailList();

        Task<EmployeeContactDetailsFamily> EmployeeFamilyContactDetailById(Guid GuidEmployeeContactDetailsFamilyId);

        Task<EmployeeContactDetailsFamily> EmployeeFamilyContactDetailUpdate(EmployeeContactDetailsFamily tblEmployeeFamilyDetail);

        Task<bool> DeleteEmployeeFamilyContactDetail(Guid GuidEmployeeContactDetailsFamilyId);

        List<EmployeeContactDetailsFamily> EmployeeFamilyConatctDetailListbyEmployeeFamilyId(Guid EmployeeFamilyId);


        Task<List<object>> GetFamilyDetailsAsync(Guid employeeId);

        //// Employe Bank Contact Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeBankDetail> CreateEmployeeBankDetail(EmployeeBankDetail tblEmployeeBankDetail);

        Task<List<EmployeeBankDetail>> BulkInsertBankDetails(List<EmployeeBankDetail> bankDetails);
        List<EmployeeBankDetail> EmployeeBankDetailList();

        Task<EmployeeBankDetail> EmployeeBankDetailById(Guid GuidEmployeeBankDetailsId);

        Task<EmployeeBankDetail> EmployeeBankDetailUpdate(EmployeeBankDetail tblEmployeeBankDetail);

        Task<bool> DeleteEmployeeBankDetail(Guid GuidEmployeeBankDetailsId);

        List<EmployeeBankDetail> EmployeeBankDetailListByEmployeeId(Guid EmployeeId);



        //// Employe Family Contact Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeFamilyDetail> CreateEmployeeFamilyDetail(EmployeeFamilyDetail employeeFamilyDetail);

        Task<List<EmployeeFamilyDetail>> BulkInsertFamilyDetails(List<EmployeeFamilyDetail> familyEntities);
        List<EmployeeFamilyDetail> EmployeeFamilyDetailList();

        Task<EmployeeFamilyDetail> EmployeeFamilyDetailById(Guid Id);

        Task<EmployeeFamilyDetail> EmployeeFamilyDetailUpdate(EmployeeFamilyDetail employeeFamilyDetail);

        Task<bool> DeleteEmployeeFamilyDetail(Guid Id);
        List<EmployeeFamilyDetail> EmployeeFamilyDetailListbyEmployeeId(Guid EmployeeId);



        ///Employe Education Contact Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeEducationDetail> CreateEmployeeEducationDetail(EmployeeEducationDetail employeeEducationDetail);

        Task<List<EmployeeEducationDetail>> BulkInsertEducationDetails(List<EmployeeEducationDetail> educationDetails);

        List<EmployeeEducationDetail> EmployeeEducationDetailList();

        Task<EmployeeEducationDetail> EmployeeEducationDetailById(Guid Id);

        Task<EmployeeEducationDetail> EmployeeEducationDetailUpdate(EmployeeEducationDetail employeeEducationDetail);

        Task<bool> DeleteEmployeeEducationDetail(Guid Id);
        List<EmployeeEducationDetail> EmployeeEductionDetailListbyEmployeeId(Guid EmployeeId);




        ///Employe Personal Contact Detail.................x......x...........x..............x......x.........x..


        Task<EmployeePersonalDetail> CreateEmployeePersonalDetail(EmployeePersonalDetail employeePersonalDetail);

        List<EmployeePersonalDetail> EmployeePersonalDetailList();

        Task<EmployeePersonalDetail> EmployeePersonalDetailById(Guid Id);

        Task<EmployeePersonalDetail> EmployeePersonalDetailUpdate(EmployeePersonalDetail employeePersonalDetail);

        Task<bool> DeleteEmployeePersonalDetail(Guid Id);
        List<EmployeePersonalDetail> EmployeePersonalDetailFieldDtoListbyEmployeeId(Guid EmployeeId);




        ///Employe  Identification Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeIdentificationProof> CreateEmployeeIdentificationDetail(EmployeeIdentificationProof employeeIdentificationDetail);

        Task<List<EmployeeIdentificationProof>> BulkInsertIdentificationProofs(List<EmployeeIdentificationProof> proofs);

        List<EmployeeIdentificationProof> EmployeeIdentificationDetailList();

        Task<EmployeeIdentificationProof> EmployeeIdentificationDetailById(Guid Id);

        Task<EmployeeIdentificationProof> EmployeeIdentificationDetailUpdate(EmployeeIdentificationProof employeeIdentificationDetail);

        Task<bool> DeleteEmployeeIdentificationDetail(Guid Id);
        List<EmployeeIdentificationProof> EmployeeIdentificationDetailListbyEmployeeId(Guid EmployeeId);





        ///Employe  Identification Detail.................x......x...........x..............x......x.........x..




        Task<EmployeeStatutoryIdentityNo> CreateEmployeeStatutoryIdentityNo(EmployeeStatutoryIdentityNo employeeStatutoryIdentityNo);

        Task<List<EmployeeStatutoryIdentityNo>> BulkInsertStatutoryIdentities(List<EmployeeStatutoryIdentityNo> identities);

        List<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityList();

        Task<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityById(Guid Id);

        Task<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityUpdate(EmployeeStatutoryIdentityNo employeeStatutoryIdentityNo);

        Task<bool> DeleteEmployeeStatutoryIdentity(Guid Id);
        List<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityListbyEmployeeId(Guid EmployeeId);



        //// Employe Family Identification Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeFamilyIdentificationProof> CreateEmployeeFamilyIdentification(EmployeeFamilyIdentificationProof employeeFamilyIdentificationProof);
        List<EmployeeFamilyIdentificationProof> EmployeeFamilyIdenficationList();

        Task<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationById(Guid EmployeeFamilyIdentificationProofId);

        Task<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationUpdate(EmployeeFamilyIdentificationProof employeeFamilyIdentificationProof);

        Task<bool> DeleteEmployeeFamilyIdentification(Guid EmployeeFamilyIdentificationProofId);

        List<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationListbyEmployeeFamilyId(Guid EmployeeFamilyId);



        //PfPreviousEmployeeDetail..........................x.....................................x.........................................x...........................................x


        Task<PfPreviousEmployeeDetail> CreatePfPreviousEmployeeDetail(PfPreviousEmployeeDetail pfPreviousEmployeeDetail);
        Task<List<PfPreviousEmployeeDetail>> BulkInsertPfPreviousEmployeeDetails(List<PfPreviousEmployeeDetail> details);
        List<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailList();

        Task<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailById(Guid PfPreviousEmployeeDetailId);

        Task<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailUpdate(PfPreviousEmployeeDetail pfPreviousEmployeeDetail);

        Task<bool> DeletePfPreviousEmployeeDetail(Guid PfPreviousEmployeeDetailId);

        List<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailListByEmployeeId(Guid EmployeeId);

        List<EmployeeBasicDetail> GetEmployeeDocumentsbyEmployeeId(Guid EmployeeId);

        Task<List<AddressDetail>> BulkInsertAddressDetails(List<AddressDetail> details);

        Task<List<EmployeeNominee>> BulkInsertNominees(List<EmployeeNominee> nominees);

        Task<List<ItPreviousEmployment>> BulkInsertItPreviousEmployments(List<ItPreviousEmployment> previousEmployments);

        Task<List<EmployeePfDetail>> BulkInsertPfdetails(List<EmployeePfDetail> pfDetails);

        Task<List<EmployeeVpfDetail>> BulkInsertVPfdetails(List<EmployeeVpfDetail> vpfDetails);

        Task<List<EmployeeEsiDetail>> BulkInsertVPfdetails(List<EmployeeEsiDetail> vpfDetails);
        Task<List<EmployeedataDto>> GetAllEmployeeReportsAsync(Guid? companyBranchId = null);
        Task<List<EmployeeNomineeType>> GetAllNomineeTypesAsync();
        Task<List<EmployeeContactDetailsFamily>> GetAllContactDetailsAsync();
        Task<ActiveEmployeeIdsDto> GetActiveEmployeeIdsAsync(Guid employeeId);
        Task<List<ActiveEmployeeIdsDto>> GetAllActiveEmployeeIdsAsync();
    }
}
