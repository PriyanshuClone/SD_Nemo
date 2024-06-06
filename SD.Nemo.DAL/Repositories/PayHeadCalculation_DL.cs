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

        public async Task<List<PayHeadCalculation>> PayHeadCommanUpdate(List<PayHeadCalculation> payHeadCalculations)
        {
            foreach (var Data in payHeadCalculations)
            {

                _SD_NemoDbContext.Entry(Data).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();
            }
            return payHeadCalculations;


        }


        //public async Task<PayHeadCalculation> PayHeadCommanUpdate(PayHeadCalculation payHeadCalculation)
        //{
        //    _SD_NemoDbContext.Entry(payHeadCalculation).State = EntityState.Modified;
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return payHeadCalculation;
        //}


        public async Task<PayHeadCalculation> PayHeadCommanByCalculationId(Guid guidPayHeadCalCulationId)
        {

            var PayHeaddto = await _SD_NemoDbContext.PayHeadCalculations.Include(D => D.PayHeadDetail).ThenInclude(P => P.PayHead).ThenInclude(G => G.PayHeadGroup).Include(Ph => Ph.PayHead).Include(C => C.CustomFormula).FirstOrDefaultAsync(x => x.PayHeadCalculationId == guidPayHeadCalCulationId);

            return PayHeaddto;

           

        }

    }
}
