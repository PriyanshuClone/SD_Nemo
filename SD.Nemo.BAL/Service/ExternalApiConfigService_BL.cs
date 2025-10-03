using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.DtoModels.ApiSettings;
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
    public class ExternalApiConfigService_BL : IExternalApiConfigService_BL
    {
        private readonly IExternalApiConfigRepository_DL _repository;
        private readonly IMapper _mapper;

        public ExternalApiConfigService_BL(IExternalApiConfigRepository_DL repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;

        }

        public async Task<ApiSetting?> GetConfigAsync(int name)
        {
            ////return await _repository.GetByNameAsync(name);
            var entity = await _repository.GetByNameAsync(name);
            if (entity == null)
                throw new Exception($"External API config '{name}' not found in DB");

            return new ApiSetting
            {
                BaseUrl = entity.BaseUrl,
                ApiKey = entity.ApiKey,
                ApiSecret = entity.ApiSecret,
                ApiVersion = entity.ApiVersion,
                IsSandbox = entity.IsSandbox
            };

            //var entity = await _repository.GetByNameAsync(name);
            //return entity != null ? _mapper.Map<ApiSetting>(entity) : null;
        }

        public async Task AddConfigAsync(ExternalApiConfigDto configDto)
        {

            var entity = _mapper.Map<ExternalApiConfig>(configDto);
            await _repository.InsertAsync(entity);
        }
        public async Task UpdateConfigAsync(ExternalApiConfigDto configDto)
        {
            var entity = await _repository.GetByIdAsync(configDto.ExternalApiConfigID);
            if (entity == null)
                throw new KeyNotFoundException("Config not found");

            _mapper.Map(configDto, entity); // update properties
            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteConfigAsync(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException("Config not found");

            await _repository.DeleteAsync(id);
        }

    }
}
