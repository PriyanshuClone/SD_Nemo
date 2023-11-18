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
        }
    }
}
