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
    public class BranchProbationSetting_BL: IBranchProbationSetting_BL
    {
        private readonly IBranchProbationSetting_DL _repository;
        private readonly IMapper _mapper;
        public BranchProbationSetting_BL(IBranchProbationSetting_DL repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BranchProbationSettingDto>> GetAllBranchProbationSettingAsync()
        {
            var entities = await _repository.GetAllBranchProbationSettingAsync();
            return _mapper.Map<IEnumerable<BranchProbationSettingDto>>(entities);
        }

        public async Task<BranchProbationSettingDto?> GetBranchProbationSettingByIdAsync(Guid id)
        {
            var entity = await _repository.GetBranchProbationSettingByIdAsync(id);
            if (entity == null)
                return null;
            return _mapper.Map<BranchProbationSettingDto>(entity);
        }

        public async Task<BranchProbationSettingDto> AddBranchProbationSettingAsync(BranchProbationSettingDto dto)
        {
            // Handle empty strings for optional Guid fields - convert to null
            if (dto.DepartmentId == Guid.Empty)
                dto.DepartmentId = null;
            
            if (dto.DesignationId == Guid.Empty)
                dto.DesignationId = null;

            // Generate new ID if not provided
            if (dto.BranchProbationSettingId == Guid.Empty)
                dto.BranchProbationSettingId = Guid.NewGuid();

            var entity = _mapper.Map<BranchProbationSetting>(dto);
            var createdEntity = await _repository.AddBranchProbationSettingAsync(entity);
            return _mapper.Map<BranchProbationSettingDto>(createdEntity);
        }

        public async Task<BranchProbationSettingDto> UpdateBranchProbationSettingAsync(BranchProbationSettingDto dto)
        {
            var entity = _mapper.Map<BranchProbationSetting>(dto);
            var updatedEntity = await _repository.UpdateBranchProbationSettingAsync(entity);
            return _mapper.Map<BranchProbationSettingDto>(updatedEntity);
        }

        public async Task<bool> DeleteBranchProbationSettingAsync(Guid id)
        {
            return await _repository.DeleteBranchProbationSettingAsync(id);
        }
    }
}
