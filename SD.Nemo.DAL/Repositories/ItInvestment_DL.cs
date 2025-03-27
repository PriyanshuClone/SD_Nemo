using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class ItInvestment_DL : IItInvestment_DL
    {

        private readonly ITenantDbContextFactory _dbContextFactory;
        public ItInvestment_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<ItInvestmentSection> CreateItInvestmentSection(ItInvestmentSection itInvestmentSection)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(itInvestmentSection);
            _SD_NemoDbContext.SaveChanges();
            return itInvestmentSection;
        }

        public List<ItInvestmentSection> ItInvestmentSectionList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ItInvestmentSections.ToList();
        }

        public async Task<ItInvestmentSection> ItInvestmentSectionById(Guid guidItInvestmentSectionId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itInvestmentSection = await _SD_NemoDbContext.ItInvestmentSections.FindAsync(guidItInvestmentSectionId);
   
            return itInvestmentSection;

        }
        public async Task<ItInvestmentSection> ItInvestmentSectionUpdate(ItInvestmentSection itInvestmentSection)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(itInvestmentSection).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return itInvestmentSection;
        }

        public async Task<bool> DeleteitInvestmentSection(Guid guidItInvestmentSectionId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var ItInvestmentSectionToDelet = await _SD_NemoDbContext.ItInvestmentSections.FirstOrDefaultAsync(x => x.Id == guidItInvestmentSectionId);
            var result = _SD_NemoDbContext.ItInvestmentSections.Remove(ItInvestmentSectionToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        ////ItInvestmentOption...............x..............x...................x...............x...........x

        public async Task<ItInvestmentOption> CreateItInvestmentOption(ItInvestmentOption itInvestmentOption)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(itInvestmentOption);
            _SD_NemoDbContext.SaveChanges();
            return itInvestmentOption;
        }

        public List<ItInvestmentOption> ItInvestmentOptionList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ItInvestmentOptions.ToList();
        }

        public async Task<ItInvestmentOption> ItInvestmentOptionById(Guid ItInvestmentOptionId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itInvestmentOption = await _SD_NemoDbContext.ItInvestmentOptions.FindAsync(ItInvestmentOptionId);

            return itInvestmentOption;

        }
        public async Task<ItInvestmentOption> ItInvestmentOptionUpdate(ItInvestmentOption itInvestmentOption)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(itInvestmentOption).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return itInvestmentOption;
        }

        public async Task<bool> DeleteitInvestmentOption(Guid ItInvestmentOptionId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itInvestmentOptionToDelet = await _SD_NemoDbContext.ItInvestmentOptions.FirstOrDefaultAsync(x => x.Id == ItInvestmentOptionId);
            var result = _SD_NemoDbContext.ItInvestmentOptions.Remove(itInvestmentOptionToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        ////ItInvestmentAmount............x............x................x...............x.............x..........x

        public async Task<ItInvestmentAmount> CreateItInvestmentAmount(ItInvestmentAmount itInvestmentAmount)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(itInvestmentAmount);
            _SD_NemoDbContext.SaveChanges();
            return itInvestmentAmount;
        }

        public List<ItInvestmentAmount> ItInvestmentAmountList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ItInvestmentAmounts.ToList();
        }

        public async Task<ItInvestmentAmount> ItInvestmentAmountById(Guid ItInvestmentAmountId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itInvestmentAmount = await _SD_NemoDbContext.ItInvestmentAmounts.FindAsync(ItInvestmentAmountId);

            return itInvestmentAmount;

        }
        public async Task<ItInvestmentAmount> ItInvestmentAmountUpdate(ItInvestmentAmount itInvestmentAmount)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(itInvestmentAmount).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return itInvestmentAmount;
        }

        public async Task<bool> DeleteitInvestmentAmount(Guid ItInvestmentAmountId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var ItInvestmentAmountToDelet = await _SD_NemoDbContext.ItInvestmentAmounts.FirstOrDefaultAsync(x => x.Id == ItInvestmentAmountId);
            var result = _SD_NemoDbContext.ItInvestmentAmounts.Remove(ItInvestmentAmountToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        ////ItOtherSourcesOfIncomeHeadDto............x............x................x...............x.............x..........x

        public async Task<ItOtherSourcesOfIncomeHead> CreateItOtherSourcesOfIncomeHead(ItOtherSourcesOfIncomeHead otherSourcesOfIncomeHead)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(otherSourcesOfIncomeHead);
            _SD_NemoDbContext.SaveChanges();
            return otherSourcesOfIncomeHead;
        }

        public List<ItOtherSourcesOfIncomeHead> ItOtherSourcesOfIncomeHeadList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ItOtherSourcesOfIncomeHeads.ToList();
        }

        public async Task<ItOtherSourcesOfIncomeHead> ItOtherSourcesOfIncomeHeadById(Guid ItOtherSourcesOfIncomeHeadId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itOtherSourcesOfIncomeHead = await _SD_NemoDbContext.ItOtherSourcesOfIncomeHeads.FindAsync(ItOtherSourcesOfIncomeHeadId);

            return itOtherSourcesOfIncomeHead;

        }
        public async Task<ItOtherSourcesOfIncomeHead> ItOtherSourcesOfIncomeHeadUpdate(ItOtherSourcesOfIncomeHead otherSourcesOfIncomeHead)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(otherSourcesOfIncomeHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return otherSourcesOfIncomeHead;
        }

        public async Task<bool> DeleteItOtherSourcesOfIncomeHead(Guid ItOtherSourcesOfIncomeHeadId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var ItOtherSourcesOfIncomeHeadToDelet = await _SD_NemoDbContext.ItOtherSourcesOfIncomeHeads.FirstOrDefaultAsync(x => x.Id == ItOtherSourcesOfIncomeHeadId);
            var result = _SD_NemoDbContext.ItOtherSourcesOfIncomeHeads.Remove(ItOtherSourcesOfIncomeHeadToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        ////ItOtherSourcesOfIncomeAmount............x............x................x...............x.............x..........x

        public async Task<ItOtherSourcesOfIncomeAmount> CreateItOtherSourcesOfIncomeAmount(ItOtherSourcesOfIncomeAmount otherSourcesOfIncomeAmount)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(otherSourcesOfIncomeAmount);
            _SD_NemoDbContext.SaveChanges();
            return otherSourcesOfIncomeAmount;
        }

        public List<ItOtherSourcesOfIncomeAmount> ItOtherSourcesOfIncomeAmountList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.ItOtherSourcesOfIncomeAmounts.ToList();
        }

        public async Task<ItOtherSourcesOfIncomeAmount> ItOtherSourcesOfIncomeAmountById(Guid ItOtherSourcesOfIncomeAmountId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var itOtherSourcesOfIncomeAmount = await _SD_NemoDbContext.ItOtherSourcesOfIncomeAmounts.FindAsync(ItOtherSourcesOfIncomeAmountId);

            return itOtherSourcesOfIncomeAmount;

        }
        public async Task<ItOtherSourcesOfIncomeAmount> ItOtherSourcesOfIncomeAmountUpdate(ItOtherSourcesOfIncomeAmount otherSourcesOfIncomeAmount)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(otherSourcesOfIncomeAmount).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return otherSourcesOfIncomeAmount;
        }

        public async Task<bool> DeleteItOtherSourcesOfIncomeAmount(Guid ItOtherSourcesOfIncomeAmountId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var ItOtherSourcesOfIncomeAmountToDelet = await _SD_NemoDbContext.ItOtherSourcesOfIncomeAmounts.FirstOrDefaultAsync(x => x.Id == ItOtherSourcesOfIncomeAmountId);
            var result = _SD_NemoDbContext.ItOtherSourcesOfIncomeAmounts.Remove(ItOtherSourcesOfIncomeAmountToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
