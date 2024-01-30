using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IItInvestment_DL
    {

        Task<ItInvestmentSection> CreateItInvestmentSection(ItInvestmentSection itInvestmentSection);
        List<ItInvestmentSection> ItInvestmentSectionList();
        Task<ItInvestmentSection> ItInvestmentSectionById(Guid guidItInvestmentSectionId);

        Task<ItInvestmentSection> ItInvestmentSectionUpdate(ItInvestmentSection itInvestmentSection);

        Task<bool> DeleteitInvestmentSection(Guid guidItInvestmentSectionId);

        ////ItInvestmentOption.........x...............x..................x................x...................x


        Task<ItInvestmentOption> CreateItInvestmentOption(ItInvestmentOption itInvestmentOption);
        List<ItInvestmentOption> ItInvestmentOptionList();
        Task<ItInvestmentOption> ItInvestmentOptionById(Guid ItInvestmentOptionId);

        Task<ItInvestmentOption> ItInvestmentOptionUpdate(ItInvestmentOption itInvestmentOption);

        Task<bool> DeleteitInvestmentOption(Guid ItInvestmentOptionId);


        ////ItInvestmentAmountDto.................x..............x................x..............x.................x


        Task<ItInvestmentAmount> CreateItInvestmentAmount(ItInvestmentAmount itInvestmentAmount);
        List<ItInvestmentAmount> ItInvestmentAmountList();
        Task<ItInvestmentAmount> ItInvestmentAmountById(Guid ItInvestmentAmountId);

        Task<ItInvestmentAmount> ItInvestmentAmountUpdate(ItInvestmentAmount itInvestmentAmount);

        Task<bool> DeleteitInvestmentAmount(Guid ItInvestmentAmountId);


        ////ItOtherSourcesOfIncomeHeadDto.................x..............x................x..............x.................x


        Task<ItOtherSourcesOfIncomeHead> CreateItOtherSourcesOfIncomeHead(ItOtherSourcesOfIncomeHead otherSourcesOfIncomeHead);
        List<ItOtherSourcesOfIncomeHead> ItOtherSourcesOfIncomeHeadList();
        Task<ItOtherSourcesOfIncomeHead> ItOtherSourcesOfIncomeHeadById(Guid ItOtherSourcesOfIncomeHeadId);

        Task<ItOtherSourcesOfIncomeHead> ItOtherSourcesOfIncomeHeadUpdate(ItOtherSourcesOfIncomeHead otherSourcesOfIncomeHead);

        Task<bool> DeleteItOtherSourcesOfIncomeHead(Guid ItOtherSourcesOfIncomeHeadId);




        ////ItOtherSourcesOfIncomeAmountDto.................x..............x................x..............x.................x


        Task<ItOtherSourcesOfIncomeAmount> CreateItOtherSourcesOfIncomeAmount(ItOtherSourcesOfIncomeAmount otherSourcesOfIncomeAmount);
        List<ItOtherSourcesOfIncomeAmount> ItOtherSourcesOfIncomeAmountList();
        Task<ItOtherSourcesOfIncomeAmount> ItOtherSourcesOfIncomeAmountById(Guid ItOtherSourcesOfIncomeAmountId);

        Task<ItOtherSourcesOfIncomeAmount> ItOtherSourcesOfIncomeAmountUpdate(ItOtherSourcesOfIncomeAmount otherSourcesOfIncomeAmount);

        Task<bool> DeleteItOtherSourcesOfIncomeAmount(Guid ItOtherSourcesOfIncomeAmountId);



    }
}
