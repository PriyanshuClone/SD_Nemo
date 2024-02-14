using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;

namespace SD.Nemo.BAL.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegistrationRequestDto, TblEmployee>()
                .ForMember(u => u.UserName, opt => opt.MapFrom(x => x.Email));
            CreateMap<CompanyRequestDto, Company>();
            CreateMap<Company, CompanyRequestDto>();
            CreateMap<CompanyBrachRequestDto, CompanyBranch>();
            CreateMap<CompanyBranch, CompanyBrachRequestDto>();
            CreateMap<CompanyBranchContactRequestDetailDto, CompanyBranchContactDetail>();
            CreateMap<CompanyBranchContactDetail, CompanyBranchContactRequestDetailDto>();

            CreateMap<EmployeeBasicDetailRequestDto, EmployeeBasicDetail>();
            CreateMap<EmployeeBasicDetail, EmployeeBasicDetailRequestDto>();

            CreateMap<EmployeeBasicDetail, EmployeeBasicDetailFieldResponseDto>();

            CreateMap<AddressDetailRequestDto, AddressDetail>();
            CreateMap<AddressDetail, AddressDetailRequestDto>();

            CreateMap<EmployeeBankDetailDto, EmployeeBankDetail>();
            CreateMap<EmployeeBankDetail, EmployeeBankDetailDto>();

            CreateMap<EmployeeCtcRequestDto, EmployeeCtc>();
            CreateMap<EmployeeCtc, EmployeeCtcRequestDto>();

            CreateMap<EmployeeCtcDetailRequestDto, EmployeeCtcDetail>();
            CreateMap<EmployeeCtcDetail, EmployeeCtcDetailRequestDto>();

            CreateMap<CtcCommon, EmployeeCtcDetail>();
            CreateMap<EmployeeCtcDetail, CtcCommon>();

            CreateMap<CtcCommon, EmployeeCtc>();
            CreateMap<EmployeeCtc, CtcCommon>();
            //CreateMap<EmployeeCtcDetail, EmployeeCtcDetailRequestDto>();

            CreateMap<LeavesTypeRequestDto, LeavesType>();
            CreateMap<LeavesType, LeavesTypeRequestDto>();

            CreateMap<LeavesPolicyRequestDto, LeavesPolicy>();
            CreateMap<LeavesPolicy, LeavesPolicyRequestDto>();


            CreateMap<EmployeeAllowedLeavesRequestDto, EmployeeAllowedLeaves>();
            CreateMap<EmployeeAllowedLeaves, EmployeeAllowedLeavesRequestDto>();

            CreateMap<EmployeeLeavesTakenRequestDto, EmployeeLeavesTaken>();
            CreateMap<EmployeeLeavesTaken, EmployeeLeavesTakenRequestDto>();

            CreateMap<ReimbursementsHeadRequestDto, ReimbursementsHead>();
            CreateMap<ReimbursementsHead, ReimbursementsHeadRequestDto>();

            CreateMap<EmployeeReimbursementRequestDto, EmployeeReimbursement>();
            CreateMap<EmployeeReimbursement, EmployeeReimbursementRequestDto>();

            CreateMap<PerquisitesHeadRequestDto, PerquisitesHead>();
            CreateMap<PerquisitesHead, PerquisitesHeadRequestDto>();

            CreateMap<EmployeePerquisiteRequestDto, EmployeePerquisite>();
            CreateMap<EmployeePerquisite, EmployeePerquisiteRequestDto>();

            CreateMap<EmployeeContactDetailDto, EmployeeContactDetail>();
            CreateMap<EmployeeContactDetail, EmployeeContactDetailDto>();

            CreateMap<EmployeeContactDetailsFamilyDto, EmployeeContactDetailsFamily>();
            CreateMap<EmployeeContactDetailsFamily, EmployeeContactDetailsFamilyDto>();


            CreateMap<EmployeeFamilyDetailDto, EmployeeFamilyDetail>();
            CreateMap<EmployeeFamilyDetail, EmployeeFamilyDetailDto>();

            CreateMap<DesignationDto, Designation>();
            CreateMap<Designation, DesignationDto>();

            CreateMap<CompanyStatutoryIdentityDto, CompanyStatutoryIdentity>();
            CreateMap<CompanyStatutoryIdentity, CompanyStatutoryIdentityDto>();

            CreateMap<EmployeeEducationDetailDto, EmployeeEducationDetail>();
            CreateMap<EmployeeEducationDetail, EmployeeEducationDetailDto>();

            CreateMap<EmployeePersonalDetailDto, EmployeePersonalDetail>();
            CreateMap<EmployeePersonalDetail, EmployeePersonalDetailDto>();


            CreateMap<EmployeeIdentificationProofDto, EmployeeIdentificationProof>();
            CreateMap<EmployeeIdentificationProof, EmployeeIdentificationProofDto>();

            CreateMap<EmployeeAttendanceDto, EmployeeAttendance>();
            CreateMap<EmployeeAttendance, EmployeeAttendanceDto>();

            CreateMap<ItHouseRentRequestDto, ItHouseRent>();
            CreateMap<ItHouseRent, ItHouseRentRequestDto>();

            CreateMap<ItHomeLoanRepaymentRequestDto, ItHomeLoanRepayment>();
            CreateMap<ItHomeLoanRepayment, ItHomeLoanRepaymentRequestDto>();

            CreateMap<ItRentalIncomeRequestDto, ItRentalIncome>();
            CreateMap<ItRentalIncome, ItRentalIncomeRequestDto>();
        }
    }
}
