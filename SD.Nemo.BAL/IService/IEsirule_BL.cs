using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IEsirule_BL
    {

        Task<EsiruleResponseDto> CreateEsirule(EsiruleDto UserForEsiruleDto);

        List<EsiruleFildeResponseDto> EsiruleList();

        Task<EsiruleFildeResponseDto> EsiruleById(Guid GuidEsiruleById);

        Task<EsiruleResponseDto> EsiruleByUpdate(EsiruleDto UserForEsiruleDto);

        Task<bool> DeleteEsirule(Guid GuidEsiruleById);

    }
}
