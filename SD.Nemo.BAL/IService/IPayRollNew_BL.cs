using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IPayRollNew_BL
    {

        Task<PayHeadResponseDto> CreatePayRollComman(PayHeadCommonDto UserForPayRoll);

        ///payheadgroupcomman..................x...................................x..........................................x.....................................x

        Task<PayHeadGroupResponse> CreatePayheadGroupComman(PayHeadGroupCommanDto UserForPayHeadGroupCommanDto);



    }
}
