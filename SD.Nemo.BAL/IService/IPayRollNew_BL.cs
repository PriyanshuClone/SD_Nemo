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

        Task<PayHeadResponseDto> CreatePayHeadCommon(PayHeadCommonDto UserForPayHeadCommonDto);

        ///payheadcommanupdate..............................x......................................x...................................x...........................................x

        Task<PayHeadResponseDto> PayHeadCommanUpdate(PayHeadCommonDto UserForPayHeadCommonDto);

        //List<PayHeadFieldResponseList> PayHeadCommanById(Guid guidPayHeadId);
        Task<List<PayHeadFieldResponseList>> PayHeadCommanById(Guid guidPayHeadId);


        ///payheadgroupcomman..................x...................................x..........................................x.....................................x

        Task<PayHeadGroupResponse> CreatePayheadGroupComman(PayHeadGroupCommanDto UserForPayHeadGroupCommanDto);



       
        Task<ProfessionalTaxResponse> CreateESICalculationMonthLimit(ESICalculationMonthLimitDto eSICalculationMonthLimitDto);
        List<ESICalculationMonthLimitDto> ESICalculationMonthLimitList();
        Task<ESICalculationMonthLimitDto> ESICalculationMonthLimitListById(Guid ESICalculationMonthLimitID);
        Task<ProfessionalTaxResponse> ESICalculationMonthLimitUpdate(ESICalculationMonthLimitDto eSICalculationMonthLimitDto);


    }
}
