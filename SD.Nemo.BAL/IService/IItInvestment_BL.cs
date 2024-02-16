using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IItInvestment_BL
    {

        Task<ItInvestmentSectionResponse> CreateItInvestmentSection(ItInvestmentSectionDto UserForEsiruleDto);

        List<ItInvestmentSectionDto> ItInvestmentSectionList();

        Task<ItInvestmentSectionDto> ItInvestmentSectionById(Guid GuidEsiruleById);

        Task<ItInvestmentSectionResponse> ItInvestmentSectionUpdate(ItInvestmentSectionDto UserForEsiruleDto);

        Task<bool> DeleteitInvestmentSection(Guid GuidEsiruleById);


        ///ItInvestmentOption.......x...............x.................x..............x............x............x


        Task<ItInvestmentOptionResponse> CreateItInvestmentOption(ItInvestmentOptionDto UserForItInvestmentOption);

        List<ItInvestmentOptionDto> ItInvestmentOptionList();

        Task<ItInvestmentOptionDto> ItInvestmentOptionById(Guid ItInvestmentOptionId);

        Task<ItInvestmentOptionResponse> ItInvestmentOptionUpdate(ItInvestmentOptionDto UserForItInvestmentOption);

        Task<bool> DeleteitInvestmentOption(Guid ItInvestmentOptionId);


        ///ItInvestmentAmountDto..x....................x...............x...............x..............x...........x   



        Task<ItInvestmentAmountResponse> CreateItInvestmentAmount(ItInvestmentAmountDto UserForItInvestmentAmountDto);

        List<ItInvestmentAmountDto> ItInvestmentAmountList();

        Task<ItInvestmentAmountDto> ItInvestmentAmountById(Guid ItInvestmentAmountId);

        Task<ItInvestmentAmountResponse> ItInvestmentAmountUpdate(ItInvestmentAmountDto UserForItInvestmentAmountDto);

        Task<bool> DeleteitInvestmentAmount(Guid ItInvestmentAmountId);


        ///ItOtherSourcesOfIncomeHeadDto..x....................x...............x...............x..............x...........x   



        Task<ItOtherSourcesOfIncomeHeadResponse> CreateItOtherSourcesOfIncomeHead(ItOtherSourcesOfIncomeHeadDto UserForItOtherSourcesOfIncomeHeadDto);

        List<ItOtherSourcesOfIncomeHeadDto> ItOtherSourcesOfIncomeHeadList();

        Task<ItOtherSourcesOfIncomeHeadDto> ItOtherSourcesOfIncomeHeadById(Guid ItOtherSourcesOfIncomeHeadId);

        Task<ItOtherSourcesOfIncomeHeadResponse> ItOtherSourcesOfIncomeHeadUpdate(ItOtherSourcesOfIncomeHeadDto UserForItOtherSourcesOfIncomeHeadDto);

        Task<bool> DeleteItOtherSourcesOfIncomeHead(Guid ItOtherSourcesOfIncomeHeadId);



        ///ItOtherSourcesOfIncomeAmountResponse..x....................x...............x...............x..............x...........x   



        Task<ItOtherSourcesOfIncomeAmountResponse> CreateItOtherSourcesOfIncomeAmount(ItOtherSourcesOfIncomeAmountDto UserForItOtherSourcesOfIncomeAmountDto);

        List<ItOtherSourcesOfIncomeAmountDto> ItOtherSourcesOfIncomeAmountList();

        Task<ItOtherSourcesOfIncomeAmountDto> ItOtherSourcesOfIncomeAmountById(Guid ItOtherSourcesOfIncomeAmountId);

        Task<ItOtherSourcesOfIncomeAmountResponse> ItOtherSourcesOfIncomeAmountUpdate(ItOtherSourcesOfIncomeAmountDto UserForItOtherSourcesOfIncomeAmountDto);

        Task<bool> DeleteItOtherSourcesOfIncomeAmount(Guid ItOtherSourcesOfIncomeAmountId);

    }
} 
