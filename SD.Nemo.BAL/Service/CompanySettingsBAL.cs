using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class CompanySettingsBAL : ICompanySettingsBAL
    {
        private readonly ICompanySettingDAL _companySettingsDAL;
        private readonly IMapper _mapper;


        public CompanySettingsBAL(ICompanySettingDAL companySettingDAL, IMapper mapper)
        {
            _companySettingsDAL = companySettingDAL;
            _mapper = mapper;
        }



        public async Task<List<CompanySettingsDTO>> GetAllSettingsAsync()
        {
            var settings = await _companySettingsDAL.GetAllCompanySettingsAsync();
            return _mapper.Map<List<CompanySettingsDTO>>(settings);
        }

        public async Task<CompanySettingsDTO> GetSettingsByIdAsync(Guid CompanySettingsId)
        {
            var setting = await _companySettingsDAL.GetCompanySettingsByIdAsync(CompanySettingsId);
            return _mapper.Map<CompanySettingsDTO>(setting);
        }


        public async Task<List<CompanySettingsDTO>> GetSettingsByCompanyIdAsync(Guid companyId)
        {
            var settings = await _companySettingsDAL.GetCompanySettingsByCompanyIdAsync(companyId);
            return _mapper.Map<List<CompanySettingsDTO>>(settings);
        }

        public async Task<bool> CreateSettingsAsync(CompanySettingsDTO settingsDto)
        {
            var entity = _mapper.Map<CompanySettings>(settingsDto);
            return await _companySettingsDAL.InsertCompanySettingsAsync(entity);
        }



        public async Task<bool> UpdateSettingsAsync(CompanySettingsDTO settingsDto)
        {
            var entity = _mapper.Map<CompanySettings>(settingsDto);
            return await _companySettingsDAL.UpdateCompanySettingsAsync(entity);
        }

        public async Task<bool> DeleteSettingsAsync(Guid CompanySettingsId)
        {
            var result = await _companySettingsDAL.DeleteCompanySettingsAsync(CompanySettingsId);
            return result;
        }



    }

}
