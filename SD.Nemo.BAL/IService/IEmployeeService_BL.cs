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
    public interface IEmployeeService_BL
    {
        Task<EmployeeBasicDetailResponseDto> CreateEmployeeBasicDetail(EmployeeBasicDetailRequestDto UserForEmployeeBasicDetail);

        Task<List<EmployeeBasicDetailRequestDto>> EmployeeBasicDetailList(Guid? companyBranchId = null);

        Task<EmployeeBasicDetailFieldResponseDto> EmployeeBasicDetailById(Guid GuidEmployeeId);

        Task<EmployeeBasicDetailResponseDto> EmployeeBasicDetailUpdate(commondto UserForEmployee);

        Task<bool> DeleteEmployeeBasicDetail(Guid GuidEmployeeId);




        //// Employe Contact Detail.................x......x...........x..............x......x.........x..

        Task<EmployeeContactDetailResponseDto> CreateEmployeeContactDetail(EmployeeContactDetailDto UserForEmployeeContactDetail);

        Task ArchiveOldContactsAsync();
        Task SetRetentionYearsAsync(string tableName, int years);

        Task<DataRetentionSetting> GetRetentionSettingAsync(string tableName);

        List<EmployeeContactDetailDto> EmployeeContactDetailList();

        Task<EmployeeContactDetailDto> EmployeeContactDetailById(Guid GuidEmployeeContactDetailsId);

        Task<EmployeeContactDetailResponseDto> EmployeeContactDetailUpdate(EmployeeContactDetailDto UserForEmployee);

        Task<bool> DeleteEmployeeContactDetail(Guid GuidEmployeeContactDetailsId);

        List<EmployeeContactDetailDto> EmployeeContactDetailListByEmployeeId(Guid EmployeeId);


        //// Employe Family Contact Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeContactDetailsFamilyResponseDto> CreateEmployeeFamilyContactDetail(EmployeeContactDetailsFamilyDto UserForEmployeeFamilyDetail);

        List<EmployeeContactDetailsFamilyDto> EmployeeFamilyContactDetailList();

        Task<EmployeeContactDetailsFamilyDto> EmployeeFamilyContactDetailById(Guid GuidEmployeeContactDetailsFamilyId);

        Task<EmployeeContactDetailsFamilyResponseDto> EmployeeFamilyContactDetailUpdate(EmployeeContactDetailsFamilyDto UserForEmployeeFamily);

        Task<bool> DeleteEmployeeFamilyContactDetail(Guid GuidEmployeeContactDetailsFamilyId);
        List<EmployeeContactDetailsFamilyDto> EmployeeFamilyConatctDetailListbyEmployeeFamilyId(Guid EmployeeFamilyId);

        Task<List<object>> GetFamilyDetailsAsync(Guid employeeId);

        //// Employe bank Contact Detail.................x......x...........x..............x......x.........x..



        Task<EmployeeBankDetailResponseDto> CreateEmployeeBankDetail(EmployeeBankDetailDto UserForEmployeeBankDetail);

        List<EmployeeBankDetailDto> EmployeeBankDetailList();

        Task<EmployeeBankDetailDto> EmployeeBankDetailById(Guid GuidEmployeeBankDetailsId);

        Task<EmployeeBankDetailResponseDto> EmployeeBankDetailUpdate(EmployeeBankDetailDto UserForEmployeeBankDetail);

        Task<bool> DeleteEmployeeBankDetail(Guid GuidEmployeeBankDetailsId);

        List<EmployeeBankDetailFieldDto> EmployeeBankDetailListByEmployeeId(Guid EmployeeId);



        //// Employe Family  Detail.................x......x...........x..............x......x.........x..

        Task<EmployeeFamilyDetailResponseDto> CreateEmployeeFamilyDetail(EmployeeFamilyDetailDto UserForEmployeeFamily);

        List<EmployeeFamilyDetailDto> EmployeeFamilyDetailList();

        Task<EmployeeFamilyDetailDto> EmployeeFamilyDetailById(Guid Id);

        Task<EmployeeFamilyDetailResponseDto> EmployeeFamilyDetailUpdate(EmployeeFamilyDetailDto UserForEmployeeFamily);

        Task<bool> DeleteEmployeeFamilyDetail(Guid Id);
        List<EmployeeFamilyDetailDto> EmployeeFamilyDetailListbyEmployeeId(Guid EmployeeId);


        //// Employe Education  Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeEducationDetailResponseDto> CreateEmployeeEducationDetail(EmployeeEducationDetailDto UserForEmployeeEducation);

        List<EmployeeEducationDetailDto> EmployeeEducationDetailList();

        Task<EmployeeEducationDetailDto> EmployeeEducationDetailById(Guid Id);

        Task<EmployeeEducationDetailResponseDto> EmployeeEducationDetailUpdate(EmployeeEducationDetailDto UserForEmployeeEduaction);

        Task<bool> DeleteEmployeeEducationDetail(Guid Id);
        List<EmployeeEducationDetailDto> EmployeeEductionDetailListbyEmployeeId(Guid EmployeeId);


        //// Employe Personal  Detail.................x......x...........x..............x......x.........x..


        Task<EmployeePersonalDetailResponseDto> CreateEmployeePersonalDetail(EmployeePersonalDetailDto UserForEmployeePersonalDetail);

        List<EmployeePersonalDetailDto> EmployeePersonalDetailList();

        Task<EmployeePersonalDetailDto> EmployeePersonalDetailById(Guid Id);

        Task<EmployeePersonalDetailResponseDto> EmployeePersonalDetailUpdate(EmployeePersonalDetailDto UserForEmployeePersonalDetail);

        Task<bool> DeleteEmployeePersonalDetail(Guid Id);
        List<EmployeePersonalDetailFieldDto> EmployeePersonalDetailFieldDtoListbyEmployeeId(Guid EmployeeId);




        //// Employe Identification  Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeIdentificationProofResponseDto> CreateEmployeeIdentificationDetail(EmployeeIdentificationProofDto UserForEmployeeIdentificationDetail);

        List<EmployeeIdentificationProofDto> EmployeeIdentificationDetailList();

        Task<EmployeeIdentificationProofDto> EmployeeIdentificationDetailById(Guid Id);

        Task<EmployeeIdentificationProofResponseDto> EmployeeIdentificationDetailUpdate(EmployeeIdentificationProofDto UserForEmployeeIdentificationDetail);

        Task<bool> DeleteEmployeeIdentificationDetail(Guid Id);
        List<EmployeeIdentificationProofDto> EmployeeIdentificationDetailListbyEmployeeId(Guid EmployeeId);




        //// Employe StatutoryIdentity.................x......x...........x..............x......x.........x..


        Task<EmployeeStatutoryIdentityNoResponseDto> CreateEmployeeStatutoryIdentityNo(EmployeeStatutoryIdentityNoDto UserForEmployeeStatutoryIdentity);

        List<EmployeeStatutoryIdentityNoDto> EmployeeStatutoryIdentityList();

        Task<EmployeeStatutoryIdentityNoDto> EmployeeStatutoryIdentityById(Guid Id);

        Task<EmployeeStatutoryIdentityNoResponseDto> EmployeeStatutoryIdentityUpdate(EmployeeStatutoryIdentityNoDto UserForEmployeeStatutoryIdentity);

        Task<bool> DeleteEmployeeStatutoryIdentity(Guid Id);
        List<EmployeeStatutoryIdentityNoDto> EmployeeStatutoryIdentityListbyEmployeeId(Guid EmployeeId);



        //EmployeeFamilyIdentificationAPis......................x..............................................x..............................................x

        Task<EmployeeContactDetailsFamilyResponseDto> CreateEmployeeFamilyIdentification(EmployeeFamilyIdentificationProofDto UserForEmployeeFamilyIdentificationProofDto);

        List<EmployeeFamilyIdentificationProofDto> EmployeeFamilyIdenficationList();

        Task<EmployeeFamilyIdentificationProofDto> EmployeeFamilyIdentificationById(Guid EmployeeFamilyIdentificationProofId);

         Task<EmployeeContactDetailsFamilyResponseDto> EmployeeFamilyIdentificationUpdate(EmployeeFamilyIdentificationProofDto UserForEmployeeFamilyIdentificationProofDto);

        Task<bool> DeleteEmployeeFamilyIdentification(Guid EmployeeFamilyIdentificationProofId);
        List<EmployeeFamilyIdentificationProofDto> EmployeeFamilyIdentificationListbyEmployeeFamilyId(Guid EmployeeFamilyId);


        ///PfPreviousEmployeeDetail.................................x....................................x.........................................x........................................x


        Task<ItPreviousEmploymentResponse> CreatePfPreviousEmployeeDetail(PfPreviousEmployeeDetailDto UserForPfPreviousEmployeeDetailDto);

        List<PfPreviousEmployeeDetailDto> PfPreviousEmployeeDetailList();

        Task<PfPreviousEmployeeDetailDto> PfPreviousEmployeeDetailById(Guid PfPreviousEmployeeDetailId);

        Task<ItPreviousEmploymentResponse> PfPreviousEmployeeDetailUpdate(PfPreviousEmployeeDetailDto UserForPfPreviousEmployeeDetailDto);

        Task<bool> DeletePfPreviousEmployeeDetail(Guid PfPreviousEmployeeDetailId);

        List<PfPreviousEmployeeDetailDto> PfPreviousEmployeeDetailListByEmployeeId(Guid EmployeeId);

        Task<List<string>> GetAllEmployeeEmailsAsync();
        Task<List<EmployeeNameCodeDto>> GetEmployeeNamesWithCodesAsync();


        List<EmployeeDocumentImagesDto> GetEmployeeDocuments(Guid employeeId);


        Task<List<EmployeeFamilyDetail>> BulkInsertFamilyDetails(List<EmployeeFamilyBulkDto> employeeFamilies);

        Task<List<NomineeWithContactDto>> GetNomineesWithContactsAsync(Guid employeeId);
        Task<ActiveEmployeeIdsDto> GetActiveEmployeeIdsAsync(Guid employeeId);
        Task<List<ActiveEmployeeIdsDto>> GetAllActiveEmployeeIdsAsync();
    }
}
