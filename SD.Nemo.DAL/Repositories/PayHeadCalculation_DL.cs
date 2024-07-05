using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class PayHeadCalculation_DL : IPayHeadCalculation_DL
    {
      private readonly SD_NemoDbContext _SD_NemoDbContext;
        public PayHeadCalculation_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
       

        public async Task<List<PayHeadCalculation>> CreatePayHeadCommon(List<PayHeadCalculation> payHeadCalculationsList)
        {
            foreach (var Data in payHeadCalculationsList)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return payHeadCalculationsList;
        }
        public async Task<PayHeadCalculation> CreatePayHeadOnUpdate(PayHeadCalculation payHeadCalculationsList)
        {
                var result = await _SD_NemoDbContext.AddAsync(payHeadCalculationsList);
                _SD_NemoDbContext.SaveChanges();

                return payHeadCalculationsList;
        }

        public async Task<PayHeadCalculation> PayHeadCommanUpdate(PayHeadCalculation payHeadCalculations)
        {

                _SD_NemoDbContext.Entry(payHeadCalculations).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();
                return payHeadCalculations;


        }


     

        public List<PayHeadCalculation> PayHeadCommanByDetailId(Guid guidPayHeadDetailId)
        {

            return _SD_NemoDbContext.PayHeadCalculations.Where(x => x.PayHeadDetailId == guidPayHeadDetailId).Include(D => D.PayHeadDetail).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup).Include(Ph => Ph.PayHead).ToList();

           

        }

    }
}
