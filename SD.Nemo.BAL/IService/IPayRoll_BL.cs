using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IPayRoll_BL
    {
        Task<PayHeadResponseDto> CreatePayHead(PayHeadDto UserForPayHead);

        List<PayHeadDto> PayHeadList();

        Task<PayHeadDto> PayHeadById(Guid guidPayHeadId);

        Task<PayHeadResponseDto> PayHeadUpdate(PayHeadDto UserForPayHead);

        Task<bool> DeletePayHead(Guid guidPayHeadId);



    }
}
