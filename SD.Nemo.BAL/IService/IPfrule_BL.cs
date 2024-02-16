using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IPfrule_BL
    {

        Task<PfruleResponse> CreatePfrule(PfruleDto UserForPfruleDto);

        List<PfruleFieldResponseDto> PfruleList();

        Task<PfruleFieldResponseDto> PfruleById(Guid GuidPfrule);

        Task<PfruleResponse> PfruleByUpdate(PfruleDto UserForPfruleDto);

        Task<bool> DeletePfrule(Guid GuidPfrule);

    }
}
