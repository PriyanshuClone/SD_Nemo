using SD.Nemo.BAL.DtoModels;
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

        List<EmployeeBasicDetailRequestDto> EmployeeBasicDetailList();

        Task<EmployeeBasicDetailRequestDto> EmployeeBasicDetailById(Guid GuidEmployeeId);

        Task<EmployeeBasicDetailResponseDto> EmployeeBasicDetailUpdate(EmployeeBasicDetailRequestDto UserForEmployee);

        Task<bool> DeleteEmployeeBasicDetail(Guid GuidEmployeeId);


        //// Employe Contact Detail.................x......x...........x..............x......x.........x..

        Task<EmployeeContactDetailResponseDto> CreateEmployeeContactDetail(EmployeeContactDetailDto UserForEmployeeContactDetail);

        List<EmployeeContactDetailDto> EmployeeContactDetailList();

        Task<EmployeeContactDetailDto> EmployeeContactDetailById(Guid GuidEmployeeContactDetailsId);

        Task<EmployeeContactDetailResponseDto> EmployeeContactDetailUpdate(EmployeeContactDetailDto UserForEmployee);

        Task<bool> DeleteEmployeeContactDetail(Guid GuidEmployeeContactDetailsId);


        //// Employe Family Contact Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeContactDetailsFamilyResponseDto> CreateEmployeeFamilyDetail(EmployeeContactDetailsFamilyDto UserForEmployeeFamilyDetail);

        List<EmployeeContactDetailsFamilyDto> EmployeeFamilyDetailList();

        Task<EmployeeContactDetailsFamilyDto> EmployeeFamilyDetailById(Guid GuidEmployeeContactDetailsFamilyId);

        Task<EmployeeContactDetailsFamilyResponseDto> EmployeeFamilyDetailUpdate(EmployeeContactDetailsFamilyDto UserForEmployeeFamily);

        Task<bool> DeleteEmployeeFamilyDetail(Guid GuidEmployeeContactDetailsFamilyId);


        //// Employe bank Contact Detail.................x......x...........x..............x......x.........x..



        Task<EmployeeBankDetailResponseDto> CreateEmployeeBankDetail(EmployeeBankDetailDto UserForEmployeeBankDetail);

        List<EmployeeBankDetailDto> EmployeeBankDetailList();

        Task<EmployeeBankDetailDto> EmployeeBankDetailById(Guid GuidEmployeeBankDetailsId);

        Task<EmployeeBankDetailResponseDto> EmployeeBankDetailUpdate(EmployeeBankDetailDto UserForEmployeeBankDetail);

        Task<bool> DeleteEmployeeBankDetail(Guid GuidEmployeeBankDetailsId);

        //// Employe Family  Detail.................x......x...........x..............x......x.........x..

        Task<EmployeeFamilyDetailResponseDto> CreateEmployeeFamily(EmployeeFamilyDetailDto UserForEmployeeFamily);

        List<EmployeeFamilyDetailDto> EmployeeFamilyList();

        Task<EmployeeFamilyDetailDto> EmployeeFamilyById(Guid Id);

        Task<EmployeeFamilyDetailResponseDto> EmployeeFamilyUpdate(EmployeeFamilyDetailDto UserForEmployeeFamily);

        Task<bool> DeleteEmployeeFamily(Guid Id);


    }
}
