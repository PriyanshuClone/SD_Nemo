using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IDesignation_BL
    {
        Task<DesignationResponseDto> CreateDesignation(DesignationDto UserForDesignation);

        List<DesignationDto> DesignationList();

        Task<DesignationDto> DesignationById(Guid guidDesignationId);

        Task<DesignationResponseDto> DesignationUpdate(DesignationDto UserForDesignation);

        Task<bool> DeleteDesignation(Guid guidDesignationId);
    }
}
