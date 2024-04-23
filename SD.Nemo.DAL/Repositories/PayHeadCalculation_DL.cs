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
        public async Task<PayHeadCalculation> CreatePayHeadAndDetailCommon(PayHeadCalculation payHeadCalculation)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadCalculation);
            _SD_NemoDbContext.SaveChanges();
            return payHeadCalculation;
        }


        public async Task<PayHeadCalculation> PayHeadCommanUpdate(PayHeadCalculation payHeadCalculation)
        {
            _SD_NemoDbContext.Entry(payHeadCalculation).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadCalculation;
        }


        public async Task<PayHeadCalculation> PayHeadCommanByCalculationId(Guid guidPayHeadCalCulationId)
        {

            var PayHeaddto = await _SD_NemoDbContext.PayHeadCalculations.Include(D => D.PayHeadDetail).Include(C => C.CustomFormula).Include(P => P.PayHead).ThenInclude(G => G.PayHeadGroup).FirstOrDefaultAsync(x => x.PayHeadCalculationId == guidPayHeadCalCulationId);

            return PayHeaddto;

            //var employee = await _SD_NemoDbContext.EmployeeBasicDetails.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).FirstOrDefaultAsync(x => x.EmployeeId == GuidEmployeeId);

            //return employee;

        }

    }
}
