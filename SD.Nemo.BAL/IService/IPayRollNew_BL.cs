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

        ///payheadandDetail............................x..........................x.............................x....................................x.......................x

        Task<PayHeadResponseDto> CreatePayHeadAndDetailCommon(PayHeadCommonDto UserForPayHeadCommonDto);

        ///payheadcommanupdate..............................x......................................x...................................x...........................................x

        Task<PayHeadResponseDto> PayHeadCommanUpdate(PayHeadCommonDto UserForPayHeadCommonDto);
        Task<PayHeadFieldResponseList> PayHeadCommanByCalculationId(Guid guidPayHeadCalCulationId);



        ///payheadgroupcomman..................x...................................x..........................................x.....................................x

        Task<PayHeadGroupResponse> CreatePayheadGroupComman(PayHeadGroupCommanDto UserForPayHeadGroupCommanDto);


    }
}
