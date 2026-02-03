using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.DtoModels.ApiSettings;
using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System.Globalization;
using System.Linq;
using static SD.Nemo.BAL.DtoModels.HolidayMasterDto;

namespace SD.Nemo.BAL.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegistrationRequestDto, Employee>()
                .ForMember(u => u.UserName, opt => opt.MapFrom(x => x.Email));

            CreateMap<EmployeeRegistrationWithContactRequestDto, Employee>()
                .ForMember(u => u.UserName, opt => opt.MapFrom(x => x.Email))
                .ForMember(u => u.FirstName, opt => opt.MapFrom(x => x.FirstName))
                .ForMember(u => u.LastName, opt => opt.MapFrom(x => x.LastName))
                .ForMember(u => u.TenantSchema, opt => opt.MapFrom(x => x.TenantSchema));

            CreateMap<EmployeeRegistrationWithContactRequestDto, EmployeeContactDetail>();

            CreateMap<RegistrationGroupTenantDto, Employee>()
                .ForMember(u => u.UserName, opt => opt.MapFrom(x => x.Email));

            CreateMap<MenuMaster, EmployeeRoleLoginDto>();
            //  .ForMember(dest => dest.MenuParent, opt => opt.MapFrom(src => src.MenuParent));

            // CreateMap<BulkRegistrationRequestDto, Employee>()
            //.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email)); // Identity requires UserName

            CreateMap<BulkRegistrationRequestDto, Employee>()
           .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email)) // Identity requires UserName
           .ForMember(dest => dest.NormalizedUserName, opt => opt.MapFrom(src => src.Email.ToUpper()))
           .ForMember(dest => dest.NormalizedEmail, opt => opt.MapFrom(src => src.Email.ToUpper()))
           .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => false))
           .ForMember(dest => dest.PhoneNumberConfirmed, opt => opt.MapFrom(src => false))
           .ForMember(dest => dest.SecurityStamp, opt => opt.MapFrom(src => Guid.NewGuid().ToString()))
           .ForMember(dest => dest.ConcurrencyStamp, opt => opt.MapFrom(src => Guid.NewGuid().ToString()))
           .ForMember(dest => dest.TenantSchema, opt => opt.MapFrom(src => src.TenantSchema))
           .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
           .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
           .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber));


            CreateMap<GroupTenantMapping, GroupTenantMappingDto>();
            CreateMap<GroupTenantMappingDto, GroupTenantMapping>();
            //RoleModule Mapping......................x.............................x.......................x.......................................x

            CreateMap<RolesRequestDto, IdentityRole>();
            CreateMap<IdentityRole, RolesRequestDto>();

            CreateMap<RolesRequestDto, Role>();
            CreateMap<Role, RolesRequestDto>();

            CreateMap<EmployeeRoleDto, EmployeeRole>();
            CreateMap<EmployeeRole, EmployeeRoleDto>();
            CreateMap<EmployeeRole, RoleRequestFieldDto>();


            CreateMap<MenuMasterDto, MenuMaster>();
            CreateMap<MenuMaster, MenuMasterDto>();
            CreateMap<MenuMaster, MenuMasterFieldDto>();


            CreateMap<MenuRoleMappingDto, MenuRoleMapping>();
            CreateMap<MenuRoleMapping, MenuRoleMappingDto>();
            CreateMap<MenuRoleMapping, MenuRoleMappingFieldDto>();


            //CompanyModule Mapping......................x.............................x.......................x.......................................x

            CreateMap<CompanyWithGroupRegitrationDto, CompanyGroup>();
            CreateMap<CompanyWithGroupRegitrationDto, Company>();


            CreateMap<CompanyGroupDto, CompanyGroup>();
            CreateMap<CompanyGroup, CompanyGroupDto>();

            CreateMap<CompanyRequestDto, Company>();
            CreateMap<Company, CompanyRequestDto>();
            CreateMap<Company, CompanyResponseFiledDto>();

            CreateMap<CompanyBrachRequestDto, CompanyBranch>();
            CreateMap<CompanyBranch, CompanyBrachRequestDto>();
            CreateMap<CompanyBranch, CompanyBrachFildResponseDto>();

            CreateMap<CompanyBranchContactRequestDetailDto, CompanyBranchContactDetail>();
            CreateMap<CompanyBranchContactDetail, CompanyBranchContactRequestDetailDto>();

            CreateMap<CompanyStatutoryIdentityDto, CompanyStatutoryIdentity>();
            CreateMap<CompanyStatutoryIdentity, CompanyStatutoryIdentityDto>();

            CreateMap<CompanyTaxDeductorDto, CompanyTaxDeductor>();
            CreateMap<CompanyTaxDeductor, CompanyTaxDeductorDto>();

            //EmployeeBasic and Related Information Mapping......................x.............................x.......................x.......................................x

            CreateMap<EmployeeBasicDetailRequestDto, EmployeeBasicDetail>();
            CreateMap<EmployeeBasicDetail, EmployeeBasicDetailRequestDto>();

            CreateMap<EmployeeCommonDto, EmployeeBasicDetail>()
                .ForMember(dest => dest.EmployeeBankDetails, opt => opt.Ignore())
                .ForMember(dest => dest.EmployeeFamilyDetails, opt => opt.Ignore())
                .ForMember(dest => dest.EmployeeEducationDetails, opt => opt.Ignore())
                .ForMember(dest => dest.ItPreviousEmployments, opt => opt.Ignore())
                .ForMember(dest => dest.PfPreviousEmployeeDetails, opt => opt.Ignore())
                .ForMember(dest => dest.EmployeeStatutoryIdentityNo, opt => opt.Ignore())
                .ForMember(dest => dest.EmployeeIdentificationProofs, opt => opt.Ignore())
                .ForMember(dest => dest.EmployeePfDetails, opt => opt.Ignore())
                .ForMember(dest => dest.EmployeeVpfDetails, opt => opt.Ignore())
                .ForMember(dest => dest.EmployeeEsiDetails, opt => opt.Ignore())
                .ForMember(dest => dest.EmployeeNomineeDetails, opt => opt.Ignore())
                .ForMember(dest => dest.AddressDetailes, opt => opt.Ignore())
                .ForMember(dest => dest.EmployeeContactDetails, opt => opt.Ignore())
                .ForMember(dest => dest.EmployeePersonalDetails, opt => opt.Ignore());
            CreateMap<EmployeeCommonDto, EmployeePersonalDetail>();

            CreateMap<EmployeeBasicDetail, EmployeeCommonDto>();
            CreateMap<EmployeePersonalDetail, EmployeeCommonDto>();

            CreateMap<InitialSetupStatus, InitialSetupStatusDto>().ReverseMap();
            CreateMap<InitialSetupStep, InitialSetupStepDto>().ReverseMap();

            CreateMap<EmployeeUploadDto, EmployeeBasicDetail>();
            CreateMap<EmployeeUploadDto, EmployeePersonalDetail>();

            CreateMap<EmployeeBankDetailDto, EmployeeBankDetail>();
            CreateMap<EmployeeStatutoryIdentityNoDto, EmployeeStatutoryIdentityNo>();

            CreateMap<EmployeeBasicDetail, EmployeeBasicDetailFieldResponseDto>();
            CreateMap<EmployeeBasicDetail, EmployeeBasicDetailSimpleDto>()
                .ForMember(dest => dest.DesignationName, opt => opt.MapFrom(src => src.Designation != null ? src.Designation.DesignationName : null))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.DepartmentName : null))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company != null ? src.Company.CompanyName : null))
                .ForMember(dest => dest.CompanyBranchName, opt => opt.MapFrom(src => src.CompanyBranch != null ? src.CompanyBranch.CompanyBranchName : null))
                .ForMember(dest => dest.EmployeeBankDetails, opt => opt.MapFrom(src => src.EmployeeBankDetails))
                .ForMember(dest => dest.AddressDetails, opt => opt.MapFrom(src => src.AddressDetailes))
                .ForMember(dest => dest.EmployeeContactDetails, opt => opt.MapFrom(src => src.EmployeeContactDetails))
                .ForMember(dest => dest.EmployeeStatutoryIdentityNos, opt => opt.MapFrom(src => src.EmployeeStatutoryIdentityNo))
                .ForMember(dest => dest.AadharNo, opt => opt.MapFrom(src => src.EmployeeIdentificationProofs.Where(x => x.EmployeeIdentificationType == "Aadhar Card").Select(x => EncryptDecryptManager.Decrypt(x.EmployeeIdentificationNo)).FirstOrDefault()))
                .ForMember(dest => dest.PanNo, opt => opt.MapFrom(src => src.EmployeeStatutoryIdentityNo != null && src.EmployeeStatutoryIdentityNo.Any() ? src.EmployeeStatutoryIdentityNo.First().EmployeePanno : null))
                .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => src.Manager != null ? $"{src.Manager.EmployeeFirstName} {src.Manager.EmployeeMiddleName ?? ""} {src.Manager.EmployeeLastName ?? ""}".Trim() : null))
                .ForMember(dest => dest.AddressLine, opt => opt.MapFrom(src => src.AddressDetailes != null && src.AddressDetailes.Any() ? src.AddressDetailes.First().AddressLine : null))
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.AddressDetailes != null && src.AddressDetailes.Any() && src.AddressDetailes.First().City != null ? src.AddressDetailes.First().City.LocationName : null))
                .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.AddressDetailes != null && src.AddressDetailes.Any() && src.AddressDetailes.First().State != null ? src.AddressDetailes.First().State.LocationName : null))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.AddressDetailes != null && src.AddressDetailes.Any() && src.AddressDetailes.First().Country != null ? src.AddressDetailes.First().Country.LocationName : null))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));
            CreateMap<EmployeeBasicDetail, SalaryEmployeeDetailsFieldDto>();
            CreateMap<EmployeeBasicDetail, EmployeeColumnReportDto>();
            CreateMap<EmployeeReport, EmployeeDataReportDto>();

            CreateMap<AddressDetailRequestDto, AddressDetail>();
            CreateMap<AddressDetail, AddressDetaillFieldResponseDto>();
            CreateMap<AddressDetail, AddressDetailRequestDto>();
            CreateMap<AddressDetail, AddressDetailSimpleDto>()
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.Country != null ? src.Country.LocationName : null))
                .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.State != null ? src.State.LocationName : null))
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City != null ? src.City.LocationName : null));

            CreateMap<AddressDetail, AddressDTo>().ReverseMap();

            CreateMap<LocationStoreDto, Location>().ReverseMap();


            CreateMap<EmployeeBankDetailDto, EmployeeBankDetail>();
            CreateMap<EmployeeBankDetail, EmployeeBankDetailDto>();
            CreateMap<EmployeeBankDetail, EmployeeBankDetailFieldDto>();
            CreateMap<EmployeeBankDetail, EmployeeBankDetailSimpleDto>()
                .ForMember(dest => dest.BankName, opt => opt.MapFrom(src => src.BankMaster != null ? src.BankMaster.BankName : null));


            CreateMap<EmployeeContactDetailDto, EmployeeContactDetail>();
            CreateMap<EmployeeContactDetail, EmployeeContactDetailDto>();
            CreateMap<EmployeeContactDetail, EmployeeContactDetailSimpleDto>();

            CreateMap<EmployeeContactDetailsFamilyDto, EmployeeContactDetailsFamily>();
            CreateMap<EmployeeContactDetailsFamily, EmployeeContactDetailsFamilyDto>();

            CreateMap<EmployeeFamilyDetailDto, EmployeeFamilyDetail>();
            CreateMap<EmployeeFamilyDetail, EmployeeFamilyDetailDto>();

            CreateMap<EmployeeFamilyIdentificationProofDto, EmployeeFamilyIdentificationProof>();
            CreateMap<EmployeeFamilyIdentificationProof, EmployeeFamilyIdentificationProofDto>();

            CreateMap<PfPreviousEmployeeDetailDto, PfPreviousEmployeeDetail>();
            CreateMap<PfPreviousEmployeeDetail, PfPreviousEmployeeDetailDto>();

            CreateMap<EmployeeEducationDetailDto, EmployeeEducationDetail>();
            CreateMap<EmployeeEducationDetail, EmployeeEducationDetailDto>();

            CreateMap<EmployeePersonalDetailDto, EmployeePersonalDetail>();
            CreateMap<EmployeePersonalDetail, EmployeePersonalDetailDto>();
            CreateMap<EmployeePersonalDetail, EmployeePersonalDetailFieldDto>()
                .ForMember(dest => dest.EmployeeBasicDetail, opt => opt.MapFrom(src => src.EmployeeBasicDetail))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

            CreateMap<EmployeeIdentificationProofDto, EmployeeIdentificationProof>();
            CreateMap<EmployeeIdentificationProof, EmployeeIdentificationProofDto>();

            CreateMap<EmployeeStatutoryIdentityNoDto, EmployeeStatutoryIdentityNo>();
            CreateMap<EmployeeStatutoryIdentityNo, EmployeeStatutoryIdentityNoDto>();
            CreateMap<EmployeeStatutoryIdentityNo, EmployeeStatutoryIdentityNoSimpleDto>();

            CreateMap<ItPreviousEmploymentDto, ItPreviousEmployment>();
            CreateMap<ItPreviousEmployment, ItPreviousEmploymentDto>();
            CreateMap<ItPreviousEmployment, ItPreviousEmploymentFieldResponse>();


            CreateMap<EmployeeNomineeCommonDto, EmployeeNomineeType>();
            CreateMap<EmployeeNomineeCommonDto, EmployeeNominee>();

            CreateMap<EmployeeNomineeTypeDto, EmployeeNomineeType>();
            CreateMap<EmployeeNomineeType, EmployeeNomineeTypeDto>();

            CreateMap<EmployeeNomineeDto, EmployeeNominee>();
            CreateMap<EmployeeNominee, EmployeeNomineeDto>();
            CreateMap<EmployeeNominee, EmployeeNomineeFIeldResponseDto>();


            //EmployeeCtc Module Mapping......................x.............................x.......................x.......................................x

            CreateMap<EmployeeCtcRequestDto, EmployeeCtc>();
            CreateMap<EmployeeCtcDetailRequestDto, EmployeeCtcDetail>();
            //CreateMap<EmployeeCtc, EmployeeCtcRequestDto>();
            //CreateMap<EmployeeCtcCommanDto, EmployeeCtc>();
            //CreateMap<EmployeeCtcCommanDto, List<EmployeeCtcDetail>>();

            CreateMap<EmployeeCtc, EmployeeCtcFieldResponse>().ForMember(H => H.EmployeeCtcDetailFeildResponseDtos, M => M.MapFrom(S => S.EmployeeCtcDetails));
            CreateMap<EmployeeCtcDetail, EmployeeCtcDetailFeildResponseDto>();

            // Mapping for EmployeeCtcAttendanceResponseDto
            CreateMap<EmployeeCtc, CtcCommon>()
                .ForMember(dest => dest.employeeCtcDetailRequestDtos, opt => opt.MapFrom(src => src.EmployeeCtcDetails));
            CreateMap<EmployeeCtcDetail, EmployeeCtcDetailRequestDto>()
                .ForMember(dest => dest.PayHeadDisplayName, opt => opt.MapFrom(src => src.PayHead != null ? src.PayHead.PayHeadDisplayName : null))
                .ForMember(dest => dest.PayHeadGroupName, opt => opt.MapFrom(src => src.PayHead != null && src.PayHead.PayHeadGroup != null ? src.PayHead.PayHeadGroup.PayHeadGroupName : null))
                .ForMember(dest => dest.PayHeadType, opt => opt.MapFrom(src => src.PayHead != null ? src.PayHead.PayHeadType : null));

            CreateMap<EmployeeBasicDetail, EmployeeCtcAttendanceResponseDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src =>
                    $"{src.EmployeeFirstName} {src.EmployeeMiddleName ?? ""} {src.EmployeeLastName ?? ""}".Trim()))
                .ForMember(dest => dest.AttendanceMonth, opt => opt.MapFrom(src =>
                    src.EmployeeAttendances != null && src.EmployeeAttendances.Any()
                        ? src.EmployeeAttendances.First().AttendanceMonth
                        : null))
                .ForMember(dest => dest.AttendanceYear, opt => opt.MapFrom(src =>
                    src.EmployeeAttendances != null && src.EmployeeAttendances.Any()
                        ? src.EmployeeAttendances.First().AttendanceYear
                        : null))
                .ForMember(dest => dest.EmployeeAttendances, opt => opt.MapFrom(src => src.EmployeeAttendances))
                .ForMember(dest => dest.EmployeeCtcs, opt => opt.MapFrom(src => src.EmployeeCtcs));

            // Mapping for EmployeeCtcAttendanceResponseDto to EmployeeCtcAttendanceUpdate
            CreateMap<EmployeeCtcAttendanceResponseDto, EmployeeCtcAttendanceUpdate>()
                .ForMember(dest => dest.EmployeeAttendances, opt => opt.MapFrom(src => src.EmployeeAttendances))
                .AfterMap((src, dest, context) =>
                {
                    // Convert EmployeeCtcDetailRequestDto list to EmployeeCtcDetail list
                    if (src.EmployeeCtcs != null && src.EmployeeCtcs.Any())
                    {
                        var ctcDetails = src.EmployeeCtcs
                            .Where(ctc => ctc.employeeCtcDetailRequestDtos != null)
                            .SelectMany(ctc => ctc.employeeCtcDetailRequestDtos)
                            .Select(dto => context.Mapper.Map<EmployeeCtcDetail>(dto))
                            .ToList();
                        dest.EmployeeCtcDetails = ctcDetails;
                    }
                    else
                    {
                        dest.EmployeeCtcDetails = new List<EmployeeCtcDetail>();
                    }
                });

            // PerquisitesHead Module Mapping......................x.............................x...........................x.......................................x

            CreateMap<PerquisitesHeadRequestDto, PerquisitesHead>();
            CreateMap<PerquisitesHead, PerquisitesHeadRequestDto>();

            CreateMap<EmployeePerquisiteRequestDto, EmployeePerquisite>();
            CreateMap<EmployeePerquisite, EmployeePerquisiteRequestDto>();

            //Department Module Mapping......................x.............................x...........................x.......................................x

            CreateMap<DepartmentDto, Department>();
            CreateMap<Department, DepartmentDto>();

            //Designation Module Mapping......................x.............................x.......................x.......................................x


            CreateMap<DesignationDto, Designation>();
            CreateMap<Designation, DesignationDto>();


            //Payhead Group Module Mapping .....................x.................................x.........................................x................................x............x

            CreateMap<PayHeadGroupDto, PayHeadGroup>();
            CreateMap<PayHeadGroup, PayHeadGroupDto>();

            CreateMap<PayHeadGroupMappingDto, PayHeadGroupMapping>();
            CreateMap<PayHeadGroupMapping, PayHeadGroupMappingDto>();
            CreateMap<PayHeadGroupMapping, PayHeadGroupCommanFieldResponseDto>();

            CreateMap<PayHeadGroupCommanDto, PayHeadGroup>();
            CreateMap<PayHeadGroupCommanDto, PayHeadGroupMapping>();
            CreateMap<PayHeadGroup, PayHeadGroupDto>().ForMember(A => A.PayHeadGroupCommanFieldResponses, M => M.MapFrom(S => S.PayHeadGroupMappings));
            CreateMap<PayHeadGroupMapping, PayHeadGroupCommanFieldResponseDto>();

            CreateMap<AttendanceRegularizationRequest, ManagerApprovelDto>();
            CreateMap<ManagerApprovelDto, AttendanceRegularizationRequest>();


            CreateMap<EmployeeAttendanceSourceDto, EmployeeAttendanceSource>();
            CreateMap<EmployeeAttendanceSource, EmployeeAttendanceSourceDto>();


            //Pay Head Module Mapping .............x............................x......................x.................................x.....................................x


            CreateMap<PayHead, PayHeadFieldResponseList>()
            .ForMember(dest => dest.payHeadDetailFieldDtos, opt => opt.MapFrom(src => src.PayHeadDetails))
            .ForMember(dest => dest.CompanyBranchId, opt => opt.MapFrom(src => src.PayHeadGroup != null && src.PayHeadGroup.PayHeadGroupMappings.Any() ? (Guid?)src.PayHeadGroup.PayHeadGroupMappings.FirstOrDefault().CompanyBranchId : null))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.PayHeadGroup != null && src.PayHeadGroup.PayHeadGroupMappings.Any() && src.PayHeadGroup.PayHeadGroupMappings.FirstOrDefault().companyBranch != null ? src.PayHeadGroup.PayHeadGroupMappings.FirstOrDefault().companyBranch.CompanyBranchName : null));

            // Mapping PayHeadDetail to PayHeadDetailFieldDto
            CreateMap<PayHeadDetail, PayHeadDetailFieldDto>()
                .ForMember(S => S.PayHeadSlabFieldDtos, opt => opt.MapFrom(S => S.PayHeadSlabs))
                .ForMember(dest => dest.PayHeadCalculationFieldDtos, opt => opt.MapFrom(src => src.PayHeadCalculations));

            CreateMap<PayHeadSlab, PayHeadSlabFieldDto>().ForMember(S => S.PayHeadSlabMappingFieldDtos, opt => opt.MapFrom(S => S.PayHeadSlabMappings));
            CreateMap<PayHeadSlabMapping, PayHeadSlabMappingFieldDto>();

            // Mapping PayHeadCalculation to PayHeadCalculationFieldDto
            CreateMap<PayHeadCalculation, PayHeadCalculationFieldDto>();

            // Mapping PayHead to PayHeadGroupResponseDto
            CreateMap<PayHead, PayHeadFieldByGroupDto>()
                .ForMember(dest => dest.PayHeadGroupName, opt => opt.MapFrom(src => src.PayHeadGroup.PayHeadGroupName))
                .ForMember(dest => dest.PayHeadFieldResponseLists, opt => opt.MapFrom(src => src.PayHeadDetails));


            //-------------------------

            CreateMap<PayHeadDto, PayHead>()
                .ForMember(dest => dest.PayHeadDetails, opt => opt.Ignore()); // Ignore to prevent EF tracking issues
            CreateMap<PayHead, PayHeadDto>()
                .ForMember(dest => dest.PayHeadDetailDto, opt => opt.MapFrom(src => src.PayHeadDetails));
            CreateMap<PayHeadDetailDto, PayHeadDetail>();
            CreateMap<PayHeadDetail, PayHeadDetailDto>();
            CreateMap<PayHeadDetail, PayHeadFieldResponseList>();
            CreateMap<PayHeadCalculation, PayHeadCalculationDto>();
            CreateMap<PayHeadCalculationDto, PayHeadCalculation>();

            CreateMap<PayHeadCalculation, PayHeadFieldResponseList>();

            CreateMap<PayHeadCommonDto, PayHead>();
            CreateMap<PayHeadCommonDto, PayHeadDetail>();
            CreateMap<PayHeadCommonDto, List<PayHeadCalculation>>();
            CreateMap<PayHeadCommonDto, List<PayHeadSlab>>();
            CreateMap<PayHeadCommonDto, List<PayHeadSlabMapping>>();
            CreateMap<PayHeadSlabDto, PayHeadSlab>();
            CreateMap<PayHeadSlabMappingDto, PayHeadSlabMapping>();

            //Payhead Template Mapping ........................x.................................x...............................................x...............................x
            CreateMap<PayHeadTemplateDto, PayHeadTemplate>();
            CreateMap<PayHeadTemplate, PayHeadTemplateDto>();
            //----------------------

            CreateMap<PayHeadTemplate, PayHeadTemplateCommanResponseDto>()
           .ForMember(dest => dest.PayHeadTemplateCommanResponseByGroupDtos,
                      opt => opt.MapFrom(src => src.PayHeadTemplateMappings
                          .Where(mapping => mapping.PayHead != null && mapping.PayHead.PayHeadGroup != null)
                          // .GroupBy(mapping => mapping.PayHead.PayHeadGroup.PayHeadGroupName)
                          .GroupBy(mapping => new
                          {
                              mapping.PayHead.PayHeadGroup.PayHeadGroupName,
                              mapping.PayHead.SerialNumber,
                              mapping.PayHead.PayHeadName
                          })
                           .OrderBy(group => group.Key.PayHeadGroupName) // Order by PayHeadGroupName first
                           .ThenBy(group => group.Key.SerialNumber) // Then by SerialNumber

                          .Select(group => new PayHeadTemplateCommanResponseByGroupDto
                          {
                              PayHeadGroupName = group.Key.PayHeadGroupName,

                              //  PayHeadName = group.Key.PayHeadName,
                              PayHeadTemplateMappingFiledResponseDtos = group
                                  .Select(mapping => new PayHeadTemplateMappingFiledResponseDto
                                  {
                                      // SerialNumber = group.Key.SerialNumber,
                                      PayHeadTemplateMappingId = mapping.PayHeadTemplateMappingId,
                                      PayHeadCalculationBasedOnFixedOrPercent = mapping.PayHeadCalculationBasedOnFixedOrPercent,
                                      PayHeadValue = mapping.PayHeadValue,
                                      PayHeadId = mapping.PayHeadId,
                                      PayHead = mapping.PayHead,
                                      PayHeadTemplateId = mapping.PayHeadTemplateId,
                                      PayheadTemplateDetailListResponseDtos = mapping.PayHeadTemplateDetails
                                          .Select(detail => new PayheadTemplateDetailListResponseDto
                                          {
                                              PayHeadTemplateDetailsId = detail.PayHeadTemplateDetailsId,
                                              PayHeadTemplateId = detail.PayHeadTemplateId,
                                              PayHeadTemplateMappingId = detail.PayHeadTemplateMappingId,
                                              PayHeadId = detail.PayHeadId,
                                              PayHead = detail.PayHead,
                                              CustomFormulaId = detail.CustomFormulaId,
                                              Status = detail.Status
                                          }).ToList(),
                                      PayHeadDetailFieldDtos = mapping.PayHead != null && mapping.PayHead.PayHeadDetails != null
                                          ? mapping.PayHead.PayHeadDetails.Select(pd => new PayHeadDetailFieldDto
                                          {
                                              PayHeadDetailId = pd.PayHeadDetailId,
                                              CalculationType = pd.CalculationType,
                                              PayHeadValue = pd.PayHeadValue,
                                              PayHeadId = pd.PayHeadId,
                                              PayHeadSlabFieldDtos = pd.PayHeadSlabs != null
                                                  ? pd.PayHeadSlabs.Select(s => new PayHeadSlabFieldDto
                                                  {
                                                      PayHeadSlabId = s.PayHeadSlabId,
                                                      PayHeadDetailId = s.PayHeadDetailId,
                                                      SlabCalculationType = s.SlabCalculationType,
                                                      StartRange = s.StartRange,
                                                      EndRange = s.EndRange,
                                                      PayHeadSlabName = s.PayHeadSlabName,
                                                      PayHeadSlabDisplayName = s.PayHeadSlabDisplayName,
                                                      SlabValue = s.SlabValue,
                                                      PayHeadSlabMappingFieldDtos = s.PayHeadSlabMappings != null
                                                          ? s.PayHeadSlabMappings.Select(m => new PayHeadSlabMappingFieldDto
                                                          {
                                                              PayHeadSlabMappingId = m.PayHeadSlabMappingId,
                                                              PayHeadSlabId = m.PayHeadSlabId,
                                                              PayHeadId = m.PayHeadId,
                                                              PayHead = m.PayHead
                                                          }).ToList()
                                                          : new List<PayHeadSlabMappingFieldDto>()
                                                  }).ToList()
                                                  : new List<PayHeadSlabFieldDto>(),
                                              PayHeadCalculationFieldDtos = pd.PayHeadCalculations != null
                                                  ? pd.PayHeadCalculations.Select(c => new PayHeadCalculationFieldDto
                                                  {
                                                      PayHeadCalculationId = c.PayHeadCalculationId,
                                                      PayHeadDetailId = c.PayHeadDetailId,
                                                      PayHeadId = c.PayHeadId,
                                                      PayHead = c.PayHead,
                                                      Status = c.Status
                                                  }).ToList()
                                                  : new List<PayHeadCalculationFieldDto>()
                                          }).ToList()
                                          : new List<PayHeadDetailFieldDto>()
                                  }).ToList()
                          }).ToList()));

            // Mapping from PayHeadTemplateMapping to PayHeadTemplateMappingFiledResponseDto
            CreateMap<PayHeadTemplateMapping, PayHeadTemplateMappingFiledResponseDto>()
                .ForMember(dest => dest.PayheadTemplateDetailListResponseDtos, opt => opt.MapFrom(src => src.PayHeadTemplateDetails));

            // Mapping from PayHeadTemplateDetail to PayheadTemplateDetailListResponseDto
            CreateMap<PayHeadTemplateDetail, PayheadTemplateDetailListResponseDto>();

            // Mapping from PayHead to PayHead (if needed)
            CreateMap<PayHead, PayHead>();

            //------------------------

            CreateMap<PayHeadTemplate, PayHeadTemplateCommanResponseByIdDto>().ForMember(H => H.PayHeadTemplateMappingFiledResponseDtos, M => M.MapFrom(S => S.PayHeadTemplateMappings));
            CreateMap<PayHeadTemplateMapping, PayHeadTemplateMappingFiledResponseDto>().ForMember(A => A.PayheadTemplateDetailListResponseDtos, M => M.MapFrom(S => S.PayHeadTemplateDetails));
            CreateMap<PayHeadTemplateDetail, PayheadTemplateDetailListResponseDto>();

            CreateMap<PayHeadTemplateCommonDto, PayHeadTemplate>();
            CreateMap<PayHeadTemplateCommonDto, List<PayHeadTemplateMapping>>();
            CreateMap<PayHeadTemplateCommonDto, List<PayHeadTemplateDetail>>();

            CreateMap<PayHeadTemplateCommonDto, PayHeadTemplate>();
            CreateMap<PayHeadTemplateMappingDto, PayHeadTemplateMapping>();
            CreateMap<PayHeadTemplateDetailDto, PayHeadTemplateDetail>();

            CreateMap<PayHeadTemplateMapping, PayHeadTemplateMappingDto>().ForMember(H => H.payHeadTemplateDetailsDto, M => M.MapFrom(S => S.PayHeadTemplateDetails));
            CreateMap<PayHeadTemplateDetail, PayHeadTemplateDetailDto>();

            CreateMap<PayHeadTemplateDetailDto, PayHeadTemplateDetail>();
            CreateMap<PayHeadTemplateDetail, PayHeadTemplateDetailDto>();
            CreateMap<PayHeadTemplateDetailDto, PayHeadTemplateDetail>();
            CreateMap<PayHeadTemplateMappingDto, PayHeadTemplateMapping>();
            CreateMap<PayHeadTemplateMapping, PayHeadTemplateMappingDto>();

            //Utility Financial Module  mapping ...............x.................................x.................................x............................x

            CreateMap<UtilityFinancialYearDto, UtilityFinancialYear>();
            CreateMap<UtilityFinancialYear, UtilityFinancialYearDto>();


            //EsiRule Module  mapping ...............x.................................x..................x....................x......................................x

            //EsiRule Module  mapping ...............x.................................x..................x....................x......................................x


            CreateMap<ItInvestmentSectionDto, ItInvestmentSection>();
            CreateMap<ItInvestmentSection, ItInvestmentSectionDto>();

            CreateMap<ItInvestmentOptionDto, ItInvestmentOption>();
            CreateMap<ItInvestmentOption, ItInvestmentOptionDto>();

            CreateMap<ItInvestmentAmountDto, ItInvestmentAmount>();
            CreateMap<ItInvestmentAmount, ItInvestmentAmountDto>();

            CreateMap<ItOtherSourcesOfIncomeHeadDto, ItOtherSourcesOfIncomeHead>();
            CreateMap<ItOtherSourcesOfIncomeHead, ItOtherSourcesOfIncomeHeadDto>();

            CreateMap<ProfessionalTaxDto, ProfessionalTax>();
            CreateMap<ProfessionalTax, ProfessionalTaxDto>();

            CreateMap<ProfessionalTaxSlabDto, ProfessionalTaxSlab>();
            CreateMap<ProfessionalTaxSlab, ProfessionalTaxSlabDto>();

            CreateMap<LabourWelfareDto, LabourWelfare>();
            CreateMap<LabourWelfare, LabourWelfareDto>();
            CreateMap<LabourWelfare, LabourWelfarefieldResponseDto>();


            CreateMap<EmployeePfDetailDto, EmployeePfDetail>();
            CreateMap<EmployeePfDetail, EmployeePfDetailDto>();

            CreateMap<EmployeeVpfDetailDto, EmployeeVpfDetail>();
            CreateMap<EmployeeVpfDetail, EmployeeVpfDetailDto>();


            CreateMap<ItHouseRentRequestDto, ItHouseRent>();
            CreateMap<ItHouseRent, ItHouseRentRequestDto>();

            CreateMap<ItHomeLoanRepaymentRequestDto, ItHomeLoanRepayment>();
            CreateMap<ItHomeLoanRepayment, ItHomeLoanRepaymentRequestDto>();

            CreateMap<ItRentalIncomeRequestDto, ItRentalIncome>();
            CreateMap<ItRentalIncome, ItRentalIncomeRequestDto>();

            CreateMap<EmployeeGratuityDto, EmployeeGratuity>();
            CreateMap<EmployeeGratuity, EmployeeGratuityDto>();

            CreateMap<EmployeeEsiDetailRequestDto, EmployeeEsiDetail>();
            CreateMap<EmployeeEsiDetail, EmployeeEsiDetailRequestDto>();

            CreateMap<LocationTypeDto, LocationType>();
            CreateMap<LocationType, LocationTypeDto>();

            CreateMap<LocationDto, Location>();
            CreateMap<Location, LocationDto>();
            CreateMap<Location, LocationResponseDto>();


            CreateMap<MinimumWagesCategoryDto, MinimumWagesCategory>();
            CreateMap<MinimumWagesCategory, MinimumWagesCategoryDto>();

            CreateMap<MinimumWagesDto, MinimumWages>();
            CreateMap<MinimumWages, MinimumWagesDto>();
            CreateMap<MinimumWages, MinimumWagesFieldDto>();


            CreateMap<CurrencyDto, Currency>();
            CreateMap<Currency, CurrencyDto>();

            CreateMap<CustomFormulaDto, CustomFormula>();
            CreateMap<CustomFormula, CustomFormulaDto>();

            CreateMap<EmployeeMonthlyPayDto, EmployeeMonthlyPay>();
            CreateMap<EmployeeMonthlyPay, EmployeeMonthlyPayDto>();

            //loan Module  mapping ...............x.................................x.....................x.................x.....................x.........................x
            CreateMap<LoanDto, Loan>();
            CreateMap<Loan, LoanDto>();
            CreateMap<Loan, LoanFieldResponse>();

            CreateMap<EmployeeLoanPaymentDto, EmployeeLoanPayment>();
            CreateMap<EmployeeLoanPayment, EmployeeLoanPaymentDto>();
            CreateMap<EmployeeLoanDueDto, EmployeeLoanDue>();
            CreateMap<EmployeeLoanDue, EmployeeLoanDueFieldDto>();


            CreateMap<EmployeeloanReqestDto, EmployeeLoanRequest>();
            CreateMap<EmployeeLoanRequest, EmployeeloanReqestDto>();


            CreateMap<LoanCommanDto, EmployeeLoanPayment>();

            CreateMap<LoanCommanDto, EmployeeLoanDue>();

            CreateMap<EmployeeLoanPayment, EmployeeLoanPaymentFieldResponse>();
            CreateMap<EmployeeLoanPayment, EmployeeLoanPaymentFieldResponse>().ForMember(A => A.EmployeeBasicDetailRequest, M => M.MapFrom(S => S.EmployeeBasicDetail))
            .ForMember(A => A.EmployeeLoanDueFieldDtos, M => M.MapFrom(S => S.EmployeeLoanDues));
            CreateMap<EmployeeLoanDue, EmployeeLoanDueFieldDto>().ForMember(A => A.EmployeeLoanRecoveryDtos, M => M.MapFrom(S => S.EmployeeLoanRecoveries));
            CreateMap<EmployeeBasicDetail, EmployeeBasicDetailRequestDto>();

            CreateMap<EmployeeLoanRecoveryDto, EmployeeLoanRecovery>();
            CreateMap<EmployeeLoanRecovery, EmployeeLoanRecoveryDto>();
            CreateMap<EmployeeLoanRecovery, EmployeeLoanRecoveryFieldResponse>();

            CreateMap<EmployeeLoanRequest, EmployeeloanResponseDto>();
            CreateMap<EmployeeLoanRequest, EmployeeloanResponseDto>().ForMember(A => A.EmployeeBasicDetailRequest, M => M.MapFrom(S => S.EmployeeBasicDetail));



            //Report Module Mapping .....................x.................................x.........................................x................................x............x

            CreateMap<EmployeeBasicDetail, EmployeeReportDto>();
            CreateMap<EmployeeBasicDetail, DesignationReportDto>();

            CreateMap<DepartmentReportDto, Department>();
            CreateMap<Department, DepartmentReportDto>();

            CreateMap<DesignationReportDto, Designation>();
            CreateMap<Designation, DesignationReportDto>();

            CreateMap<EmployeeContactDetail, EmployeeContactDetailReportDto>();
            CreateMap<EmployeeEducationDetail, EmployeeEducationDetailReportDto>();
            CreateMap<EmployeeNominee, EmployeeNomineeReportDto>();

            CreateMap<EmployeeFamilyDetail, EmployeeFamilyContactDetailReportDto>().ForMember(H => H.EmployeeContactDetailsFamilyDtos, M => M.MapFrom(S => S.EmployeeContactDetailsFamilies));
            CreateMap<EmployeeContactDetailsFamily, EmployeeContactDetailsFamilyDto>();

            CreateMap<EmployeeBasicDetail, Employeeform11DetailsDto>();
            CreateMap<Employeeform11DetailsDto, EmployeeBasicDetail>();

            CreateMap<EmployeeBasicDetail, Form3AReportDto>();
            CreateMap<Form3AReportDto, EmployeeBasicDetail>();

            // Salary Module mapping ...................x...................................x..................................x...........................x......................x

            CreateMap<EmployeeBasicDetail, SalaryEmployeeDetailsFieldDto>().ForMember(H => H.SalaryEmployeeCtcFieldDtos, M => M.MapFrom(S => S.EmployeeCtcs))
                .ForMember(H => H.SalaryEmployeeBankDetailDtos, M => M.MapFrom(S => S.EmployeeBankDetails))
                .ForMember(H => H.EmployeeAttendanceDtos, M => M.MapFrom(S => S.EmployeeAttendances))
                .ForMember(H => H.SalaryLoanPaymentFieldDtos, M => M.MapFrom(S => S.EmployeeLoanPayments));

            CreateMap<EmployeeCtc, SalaryEmployeeCtcFieldDto>().ForMember(A => A.EmployeeCtcDetailFeildResponseDtos, M => M.MapFrom(S => S.EmployeeCtcDetails));

            CreateMap<EmployeeLoanPayment, SalaryLoanPaymentFieldDto>().ForMember(A => A.EmployeeLoanDueFieldDtos, M => M.MapFrom(S => S.EmployeeLoanDues));

            CreateMap<EmployeeCtcDetail, EmployeeCtcDetailFeildResponseDto>();

            CreateMap<EmployeeLoanDue, EmployeeLoanDueFieldDto>().ForMember(A => A.EmployeeLoanRecoveryDtos, M => M.MapFrom(S => S.EmployeeLoanRecoveries));

            CreateMap<EmployeeBankDetail, SalaryEmployeeBankDetailDto>();
            CreateMap<EmployeeAttendance, EmployeeAttendanceDto>();

            CreateMap<SalarySecondDto, Salary>();

            CreateMap<SalaryDetailDto, SalaryDetail>();
            CreateMap<SalaryDetail, SalaryDetailDto>();

            CreateMap<SalaryLoanRecoveryDto, SalaryLoanRecovery>();
            CreateMap<SalaryDto, Salary>();
            CreateMap<SalaryUpdateDto, Salary>();

            CreateMap<Salary, SalaryFieldResponseDto>()
                .ForMember(H => H.EmployeeBasicDetail, M => M.MapFrom(S => S.EmployeeBasicDetail))
                .ForMember(H => H.EmployeeAttendance, M => M.MapFrom(S => S.EmployeeAttendance))
                .ForMember(H => H.EmployeeBankDetail, M => M.MapFrom(S => S.EmployeeBankDetail))
                .ForMember(H => H.SalaryDetailFieldDtos, M => M.MapFrom(S => S.SalaryDetails))
                .ForMember(H => H.SalaryLoanRecoveryFieldDtos, M => M.MapFrom(S => S.SalaryLoanRecoveries))
                .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.CompanyBranch != null ? src.CompanyBranch.Currency : null));

            CreateMap<Currency, Currencydto>();


            CreateMap<SalaryDetail, SalaryDetailFieldDto>()
                .ForMember(dest => dest.PayHeadName, opt => opt.MapFrom(src => src.PayHead != null ? src.PayHead.PayHeadName : null))
                .ForMember(dest => dest.PayHeadGroupName, opt => opt.MapFrom(src => (src.PayHead != null && src.PayHead.PayHeadGroup != null) ? src.PayHead.PayHeadGroup.PayHeadGroupName : null))
                .ForMember(dest => dest.SerialNumber, opt => opt.MapFrom(src => src.PayHead != null ? src.PayHead.SerialNumber : null));

            CreateMap<SalaryLoanRecovery, SalaryLoanRecoveryFieldDto>();

            // Updated mapping for SalaryReportFieldDto to use simplified DTOs to avoid circular references
            CreateMap<Salary, SalaryReportFieldDto>()
                .ForMember(H => H.SalaryDetailFieldDtos, M => M.MapFrom(S => S.SalaryDetails))
                .ForMember(H => H.SalaryLoanRecoveryFieldDtos, M => M.MapFrom(S => S.SalaryLoanRecoveries))
                .ForMember(H => H.EmployeeBasicDetail, M => M.MapFrom(S => S.EmployeeBasicDetail))
                .ForMember(H => H.EmployeeAttendance, M => M.MapFrom(S => S.EmployeeAttendance))
                .ForMember(H => H.EmployeeBankDetail, M => M.MapFrom(S => S.EmployeeBankDetail))
                .ForMember(H => H.EmployeeleaveDetails, M => M.MapFrom(S => S.EmployeeBasicDetail != null ? S.EmployeeBasicDetail.EmployeeleaveDetails : null))
                .ForMember(H => H.LeaveTypeMaster, M => M.Ignore());

            // Mappings for simplified DTOs to avoid circular references in Swagger
            CreateMap<EmployeeBasicDetail, EmployeeBasicDetailForSalaryReportDto>()
                .ForMember(dest => dest.DesignationName, opt => opt.MapFrom(src => src.Designation != null ? src.Designation.DesignationName : null))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.DepartmentName : null))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company != null ? src.Company.CompanyName : null))
                .ForMember(dest => dest.CompanyBranchName, opt => opt.MapFrom(src => src.CompanyBranch != null ? src.CompanyBranch.CompanyBranchName : null))
                .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => src.Manager != null ? $"{src.Manager.EmployeeFirstName} {src.Manager.EmployeeMiddleName ?? ""} {src.Manager.EmployeeLastName ?? ""}".Trim() : null))
                .ForMember(dest => dest.EmployeePfno, opt => opt.MapFrom(src => src.EmployeeStatutoryIdentityNo != null ? src.EmployeeStatutoryIdentityNo.Select(x => x.EmployeePfno).FirstOrDefault() : null))
                .ForMember(dest => dest.EmployeeEsino, opt => opt.MapFrom(src => src.EmployeeStatutoryIdentityNo != null ? src.EmployeeStatutoryIdentityNo.Select(x => x.EmployeeEsino).FirstOrDefault() : null))
                .ForMember(dest => dest.EmployeeUanno, opt => opt.MapFrom(src => src.EmployeeStatutoryIdentityNo != null ? src.EmployeeStatutoryIdentityNo.Select(x => x.EmployeeUanno).FirstOrDefault() : null))
                .ForMember(dest => dest.EmployeePanno, opt => opt.MapFrom(src => src.EmployeeStatutoryIdentityNo != null ? src.EmployeeStatutoryIdentityNo.Select(x => x.EmployeePanno).FirstOrDefault() : null));

            CreateMap<EmployeeAttendance, EmployeeAttendanceSimpleDto>();

            CreateMap<LeaveTypeMaster, LeaveTypeMasterSimpleDto>();

            CreateMap<EmployeeleaveDetail, EmployeeleaveDetailSimpleDto>()
                .ForMember(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => src.LeaveTypeMaster != null ? src.LeaveTypeMaster.LeaveTypeName : null));

            CreateMap<PayHead, PayHeadSimpleDto>()
                .ForMember(dest => dest.PayHeadGroupName, opt => opt.MapFrom(src => src.PayHeadGroup != null ? src.PayHeadGroup.PayHeadGroupName : null));

            CreateMap<EmployeeCtcDetail, EmployeeCtcDetailSimpleDto>();

            CreateMap<EmployeeLoanRecovery, EmployeeLoanRecoverySimpleDto>();

            CreateMap<SalaryDetail, SalaryDetailReportDto>();

            CreateMap<SalaryLoanRecovery, SalaryLoanRecoveryReportDto>();

            CreateMap<SalaryFreezingDto, SalaryFreezing>();
            CreateMap<SalaryFreezing, SalaryFreezingFieldDto>();






            //Employee Attendence Module Mapping......................x.............................x.......................x.......................................x


            CreateMap<EmployeeAttendanceListDto, List<EmployeeAttendance>>();
            CreateMap<EmployeeAttendanceDto, EmployeeAttendance>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Statu));
            CreateMap<EmployeeAttendance, EmployeeAttendanceDto>()
                .ForMember(dest => dest.Statu, opt => opt.MapFrom(src => src.Status));
            CreateMap<EmployeeAttendance, EmployeeAttendanceFieldDto>().ForMember(H => H.EmployeeBasicDetailRequest, M => M.MapFrom(S => S.EmployeeBasicDetail));
            CreateMap<EmployeeAttendance, EmployeeAttendancesFieldDto>().ForMember(H => H.EmployeeBasicDetailRequest, M => M.MapFrom(S => S.EmployeeBasicDetail));

            CreateMap<EmployeeBasicDetail, EmployeeBasicDetailRequestDto>();

            CreateMap<AttendenceSource, AttendenceSourceDto>();
            CreateMap<AttendenceSourceDto, AttendenceSource>();

            CreateMap<AttendenceSource, AttendenceSourceDto>()
          .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.CompanyBranchId));
            CreateMap<AttendenceSourceDto, AttendenceSource>()
             .ForMember(dest => dest.CompanyBranchId, opt => opt.MapFrom(src => src.BranchId));


            CreateMap<EmployeeMovement, EmployeeMovementDto>();
            CreateMap<EmployeeMovementDto, EmployeeMovement>();

            CreateMap<EmployeeMovement, Employeeselfmomentdto>();
            CreateMap<Employeeselfmomentdto, EmployeeMovement>();


            CreateMap<EmployeeMovement, EmployeeMovemenetRegisterDto>();
            CreateMap<EmployeeMovemenetRegisterDto, EmployeeMovement>();

            CreateMap<EmployeeMovement, EmployeeDailySummaryDto>();
            CreateMap<EmployeeDailySummaryDto, EmployeeMovement>();




            CreateMap<HolidayMasterDto, HolidayMaster>()
             .ForMember(dest => dest.Date,
            opt => opt.MapFrom(src => new DateTimeOffset(src.Date.Date, TimeSpan.Zero).ToUnixTimeSeconds()))
          .ForMember(dest => dest.CompanyBranchId, opt => opt.MapFrom(src => src.BranchId));

            CreateMap<HolidayMaster, HolidayMasterDto>()
             .ForMember(dest => dest.Date,
            opt => opt.MapFrom(src => DateTimeOffset.FromUnixTimeSeconds(src.Date).UtcDateTime.Date))
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.CompanyBranchId));


            CreateMap<HolidayMaster, HolidayMasterResponseDto>()
             .ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateTimeOffset.FromUnixTimeSeconds(src.Date).UtcDateTime.Date))
             .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.CompanyBranchId))
             .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.CompanyBranch.CompanyBranchName));

            CreateMap<HolidayMasterResponseDto, HolidayMaster>()
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => new DateTimeOffset(src.Date.Date, TimeSpan.Zero).ToUnixTimeSeconds()))
                .ForMember(dest => dest.CompanyBranchId, opt => opt.MapFrom(src => src.BranchId))
                .ForPath(dest => dest.CompanyBranch.CompanyBranchName, opt => opt.MapFrom(src => src.BranchName));

            CreateMap<commondto, EmployeeBasicDetail>().ReverseMap();
            CreateMap<commondto, EmployeePersonalDetail>().ReverseMap();



            CreateMap<AttendanceRegularizationRequest, AttendanceRegularizationRequestsDto>();
            CreateMap<AttendanceRegularizationRequestsDto, AttendanceRegularizationRequest>();

            CreateMap<RegularizationTypeMaster, RegularizationTypeMasterDto>();
            CreateMap<RegularizationTypeMasterDto, RegularizationTypeMaster>();

            CreateMap<LeaveTypeMaster, Leavemasterdto>();
            CreateMap<Leavemasterdto, LeaveTypeMaster>();


            CreateMap<LeaveTypeMaster, Leavemasterdto>()
           .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.CompanyBranchId));


            CreateMap<Leavemasterdto, LeaveTypeMaster>()
           .ForMember(dest => dest.CompanyBranchId, opt => opt.MapFrom(src => src.BranchId));

            CreateMap<LeaveApply, LeaveapplyResponseDto>()
                .ForMember(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => src.LeaveTypeMaster != null ? src.LeaveTypeMaster.LeaveTypeName : null))
                .ForMember(dest => dest.EmployeeCode, opt => opt.MapFrom(src => src.EmployeeBasicDetails != null ? src.EmployeeBasicDetails.EmployeeCode : null))
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.EmployeeBasicDetails != null
                    ? $"{src.EmployeeBasicDetails.EmployeeFirstName} {src.EmployeeBasicDetails.EmployeeMiddleName ?? ""} {src.EmployeeBasicDetails.EmployeeLastName ?? ""}".Trim()
                    : null));
            CreateMap<LeaveapplyResponseDto, LeaveApply>();


            // Reimburshment Mapping..............................................x.................................x............................................x
            CreateMap<ReimbursementsHeadRequestDto, ReimbursementsHead>();
            CreateMap<ReimbursementsHead, ReimbursementsHeadRequestDto>();

            CreateMap<EmployeeReimbursementRequestDto, EmployeeReimbursement>();
            CreateMap<EmployeeReimbursement, EmployeeReimbursementRequestDto>();

            CreateMap<ReimburshmentMasterDto, ReimburshmentMaster>();
            CreateMap<ReimburshmentMaster, ReimburshmentMasterDto>();

            CreateMap<ReimburshmentLimitsDto, ReimburshmentLimits>();
            CreateMap<ReimburshmentLimits, ReimburshmentLimitsDto>();
            CreateMap<ReimburshmentLimits, ReimburshmentLimitsFieldDto>();
            CreateMap<ReimburshmentLimitsupdateDto, ReimburshmentLimits>();
            CreateMap<ReimburshmentLimits, ReimburshmentLimitsupdateDto>();











            CreateMap<ReimbursementRequestDto, ReimbursementRequest>();
            CreateMap<ReimbursementRequest, ReimbursementRequestDto>();
            CreateMap<ReimbursementRequest, ReimbursementRequestFieldDto>();


            CreateMap<ReimbursementRequestStatusDto, ReimbursementRequestStatus>();
            CreateMap<ReimbursementRequestStatus, ReimbursementRequestStatusDto>();
            CreateMap<ReimbursementRequestStatus, ReimbursementRequestStatusFieldDto>();




            CreateMap<BranchAddressDetailDto, BranchAddressDetail>();
            CreateMap<BranchAddressDetail, BranchAddressDetailDto>();
            CreateMap<BranchAddressDetail, BranchAddressDetailFieldDto>();

            //BonusParameter  Mapping..............................................x.................................x............................................x

            CreateMap<BonusRuleDto, BonusRule>();
            CreateMap<BonusRule, BonusRuleDto>();
            CreateMap<BonusRule, BonusRuleResponseDto>();


            CreateMap<BonusParameterDto, BonusParameter>();
            CreateMap<BonusParameter, BonusParameterDto>();
            CreateMap<BonusParameter, BonusParameterFieldDto>();
            CreateMap<EmployeeEligibiltyDetailDto, EmployeeEligibiltyDetail>();
            CreateMap<EmployeeEligibiltyDetail, EmployeeEligibiltyDetailReponseDto>();

            CreateMap<BonusFreezingDto, BonusFreezing>();
            CreateMap<BonusFreezing, BonusFreezingDto>();


            CreateMap<EmployeeDetailsResponseModelDto, EmployeeBonusEligibiltyRequestDto>();
            CreateMap<FixedSalaryResponseModelDto, FixedSalaryResponseDto>();

            CreateMap<BonusCalculationDto, BonusCalculation>();
            CreateMap<BonusCalculation, BonusCalculationDto>();

            CreateMap<BonusDisbursementDto, BonusDisbursement>();
            CreateMap<BonusDisbursement, BonusDisbursementDto>();
            CreateMap<BonusDisbursement, BonusDisbursementFieldResponseDto>();



            CreateMap<FixedSalaryResponseModelDto, TDSSalaryResponseDto>();
            //BankMaster  Mapping..............................................x.................................x............................................x

            CreateMap<BankMasterDto, BankMaster>();
            CreateMap<BankMaster, BankMasterDto>();
            CreateMap<BankMaster, BankMasterFieldResponseDto>();

            CreateMap<CompanySettings, CompanySettingsDTO>();
            CreateMap<CompanySettingsDTO, CompanySettings>();

            CreateMap<AnnualComponents, AnnualComponentsDto>();
            CreateMap<AnnualComponentsDto, AnnualComponents>();
            CreateMap<AnnualComponents, AnnualComponentsResponseDto>();



            CreateMap<EmployeeBankDetail, EmployeeSelfDTO>();
            CreateMap<EmployeeSelfDTO, EmployeeBankDetail>();



            CreateMap<UpdateEmployeeDTO, EmployeeBasicDetail>();

            CreateMap<EmployeeFamilyUpdatedDTO, EmployeeBasicDetail>();


            CreateMap<LeaveApply, LeaveapplyDto>();
            CreateMap<LeaveapplyDto, LeaveApply>();




            CreateMap<EmployeeleaveDetail, EmployeeleavedetailDto>();
            CreateMap<EmployeeleavedetailDto, EmployeeleaveDetail>();

            CreateMap<BonusFreezing, BonusFreezingDto>()
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company.CompanyName))
                .ForMember(dest => dest.CompanyBranchName, opt => opt.MapFrom(src => src.CompanyBranch.CompanyBranchName));


            CreateMap<EmployeeBonusDisbursmentDetailDto, EmployeeBonusDisbursmentDetail>();
            CreateMap<EmployeeBonusDisbursmentDetail, EmployeeBonusDisbursmentDetailDto>();

            CreateMap<Gratuity, GratuityPostDto>().ReverseMap();

            CreateMap<GratuityRule, GratuityRuleDto>().ReverseMap();


            CreateMap<ArrearMaster, ArrearMasterDto>();
            CreateMap<ArrearMasterDto, ArrearMaster>();


            //CreateMap<Shift, ShiftDto>();
            //CreateMap<ShiftDto, Shift>();
            // Entity → DTO
            CreateMap<Shift, ShiftDto>()
                .ForMember(dest => dest.StartTime, opt => opt.MapFrom(src => DateTime.Today.Add(src.StartTime).ToString("hh:mm tt")))
                .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => DateTime.Today.Add(src.EndTime).ToString("hh:mm tt")))
                .ForMember(dest => dest.StartTimeGracePeriod, opt => opt.MapFrom(src => src.StartTimeGracePeriod.ToString(@"hh\:mm")))
                .ForMember(dest => dest.EndTimeGracePeriod, opt => opt.MapFrom(src => src.EndTimeGracePeriod.ToString(@"hh\:mm")))
                .ForMember(dest => dest.WorkDuration, opt => opt.MapFrom(src => src.WorkDuration.ToString(@"hh\:mm")))
                .ForMember(dest => dest.HalfDayDuration, opt => opt.MapFrom(src => src.HalfDayDuration.ToString(@"hh\:mm")))
                .ForMember(dest => dest.MaximumBreakDuration, opt => opt.MapFrom(src => src.MaximumBreakDuration.ToString(@"hh\:mm")))

                .ForMember(dest => dest.RemainingEmployeesInShift, opt => opt.MapFrom(src =>
                    Math.Max(0, src.NoOFEmployeesInShift - (src.ShiftAllocations != null ? src.ShiftAllocations.Count : 0))));

            // DTO → Entity
            CreateMap<ShiftDto, Shift>()
                .ForMember(dest => dest.StartTime, opt => opt.MapFrom(src => DateTime.Parse(src.StartTime).TimeOfDay))
                .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => DateTime.Parse(src.EndTime).TimeOfDay))
                .ForMember(dest => dest.StartTimeGracePeriod, opt => opt.MapFrom(src => TimeSpan.Parse(src.StartTimeGracePeriod)))
                .ForMember(dest => dest.EndTimeGracePeriod, opt => opt.MapFrom(src => TimeSpan.Parse(src.EndTimeGracePeriod)))
                .ForMember(dest => dest.HalfDayDuration, opt => opt.MapFrom(src => TimeSpan.Parse(src.HalfDayDuration)))
                .ForMember(dest => dest.MaximumBreakDuration, opt => opt.MapFrom(src => TimeSpan.Parse(src.MaximumBreakDuration)))

                .ForMember(dest => dest.WorkDuration, opt => opt.MapFrom(src => TimeSpan.Parse(src.WorkDuration)));

            // .ForMember(dest => dest.WorkDuration, opt => opt.Ignore()); // auto-calc in service


            CreateMap<ShiftAllocation, ShiftAllocationDto>();
            CreateMap<ShiftAllocationDto, ShiftAllocation>();

            CreateMap<ShiftAllocation, ShiftAllocationResponseDto>();
            CreateMap<ShiftChangeAndSwap, ShiftChangeAndSwapDto>();
            CreateMap<ShiftChangeAndSwapDto, ShiftChangeAndSwap>();

            CreateMap<ShiftChangeAndSwap, ShiftChangeAndSwapResponseDto>()
           .ForMember(dest => dest.ReplacedEmployee, opt => opt.MapFrom(src => src.ReplacedEmployee))
           .ForMember(dest => dest.CurrentShift, opt => opt.MapFrom(src => src.CurrentShift))
           .ForMember(dest => dest.RequestShift, opt => opt.MapFrom(src => src.RequestShift));

            CreateMap<EmployeeArrearDto, EmployeeArrear>()
            .ForMember(dest => dest.EmployeeArrearId, opt => opt.MapFrom(src => Guid.NewGuid())); // New ID

            CreateMap<EmployeeArrearDetailDto, EmployeeArrearDetail>()
                .ForMember(dest => dest.EmployeeArrearDetailId, opt => opt.MapFrom(src => Guid.NewGuid()));


            CreateMap<BranchOvertimeSetting, BranchOvertimeSettingDto>();
            CreateMap<BranchOvertimeSettingDto, BranchOvertimeSetting>();
            CreateMap<EmployeeAttendanceSetup, EmployeeAttendanceSetupDto>();
            CreateMap<EmployeeAttendanceSetupDto, EmployeeAttendanceSetup>();

            CreateMap<OvertimeDailyDetail, OvertimeDailyDetailDto>();
            CreateMap<OvertimeDailyDetailDto, OvertimeDailyDetail>();

            CreateMap<EmployeeArrear, EmployeeArrearResponseDto>();
            CreateMap<EmployeeArrearDetail, EmployeeArrearDetailResponseDto>()
                       .ForMember(dest => dest.PayHeadName,
                                  opt => opt.MapFrom(src => src.PayHead.PayHeadName));

            CreateMap<ApiSetting, ExternalApiConfig>()
           .ForMember(dest => dest.ExternalApiConfigID, opt => opt.Ignore()) // will be auto-generated
           .ForMember(dest => dest.Name, opt => opt.Ignore())                // you’ll set it manually
           .ForMember(dest => dest.Status, opt => opt.MapFrom(src => 1));   // default active

            // Entity → DTO
            CreateMap<ExternalApiConfig, ApiSetting>();
            CreateMap<ExternalApiConfigDto, ExternalApiConfig>();

            CreateMap<PanVerifyRequestDto, SandBoxAPIRequest>();
            //.ForMember(dest => dest.Data, opt => opt.MapFrom(src => JsonSerializer.Serialize(src)));


            CreateMap<AttendencePolicy, AttendencePolicyDto>().ReverseMap();
            CreateMap<TDSStandardDeduction, TDSStandardDeductionDto>().ReverseMap();


            CreateMap<BranchProbationSetting, BranchProbationSettingDto>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.DepartmentName : null))
                .ForMember(dest => dest.DesignationName, opt => opt.MapFrom(src => src.Designation != null ? src.Designation.DesignationName : null));
            CreateMap<BranchProbationSettingDto, BranchProbationSetting>()
                .ForMember(dest => dest.CompanyBranch, opt => opt.Ignore())
                .ForMember(dest => dest.Department, opt => opt.Ignore())
                .ForMember(dest => dest.Designation, opt => opt.Ignore());
            CreateMap<TDSSlabsSettingDto, TDSSlabsSetting>().ReverseMap();

            CreateMap<ESICalculationMonthLimit, ESICalculationMonthLimitDto>().ReverseMap();



            CreateMap<ResponsiblityMasterDto, ResponsiblityMaster>();
            CreateMap<ResponsiblityMaster, ResponsiblityMasterDto>();

            CreateMap<ResponsiblityArchMappingDto, ResponsiblityArchMapping>();
            CreateMap<ResponsiblityArchMapping, ResponsiblityArchMappingDto>();

            CreateMap<EmployeeResponsblityMappingDto, EmployeeResponsblityMapping>();
            CreateMap<EmployeeResponsblityMapping, EmployeeResponsblityMappingDto>();

        }
    }
}
