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
    public class PayRoll_DL : IPayRoll_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public PayRoll_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<PayHead> CreatePayHead(PayHead payHead)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHead);
            _SD_NemoDbContext.SaveChanges();
            return payHead;
        }

        public List<PayHead> PayHeadList()
        {
            var result = _SD_NemoDbContext;
            return result.PayHeads.ToList();
        }

        public async Task<PayHead> PayHeadById(Guid guidPayHeadId)
        {

            var PayHeaddto = await _SD_NemoDbContext.PayHeads.FindAsync(guidPayHeadId);

            return PayHeaddto;

        }
        public async Task<PayHead> PayHeadUpdate(PayHead payHead)
        {
            _SD_NemoDbContext.Entry(payHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHead;
        }

        public async Task<bool> DeletePayHead(Guid guidPayHeadId)
        {
            var payheadToDelet = await _SD_NemoDbContext.PayHeads.FirstOrDefaultAsync(x => x.PayHeadId == guidPayHeadId);
            var result = _SD_NemoDbContext.PayHeads.Remove(payheadToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        /// Payheadtemplate................x................................x.......................x


        public async Task<PayHeadTemplate> CreatePayHeadTemplate(PayHeadTemplate payHeadTemplate)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadTemplate);
            _SD_NemoDbContext.SaveChanges();
            return payHeadTemplate;
        }

        public List<PayHeadTemplate> PayHeadTemplateList()
        {
            var result = _SD_NemoDbContext;
            return result.PayHeadTemplates.ToList();
        }

        public async Task<PayHeadTemplate> PayHeadTemplateById(Guid guidPayHeadTemplateId)
        {

            var PayHeadTemplatedto = await _SD_NemoDbContext.PayHeadTemplates.FindAsync(guidPayHeadTemplateId);

            return PayHeadTemplatedto;

        }
        public async Task<PayHeadTemplate> PayHeadTemplateUpdate(PayHeadTemplate payHeadTemplate)
        {
            _SD_NemoDbContext.Entry(payHeadTemplate).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadTemplate;
        }

        public async Task<bool> DeletePayHeadTemplate(Guid guidPayHeadTemplateId)
        {
            var payheadTemplateToDelet = await _SD_NemoDbContext.PayHeadTemplates.FirstOrDefaultAsync(x => x.PayHeadTemplateId == guidPayHeadTemplateId);
            var result = _SD_NemoDbContext.PayHeadTemplates.Remove(payheadTemplateToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        /////PayHeadTemplateDetail...................x............................x......................x........................x




        public async Task<PayHeadTemplateDetail> CreatePayHeadTemplateDetail(PayHeadTemplateDetail payHeadTemplateDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadTemplateDetail);
            _SD_NemoDbContext.SaveChanges();
            return payHeadTemplateDetail;
        }

        public List<PayHeadTemplateDetail> PayHeadTemplateDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.PayHeadTemplateDetails.ToList();
        }

        public async Task<PayHeadTemplateDetail> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId)
        {

            var PayHeadTemplateDetail = await _SD_NemoDbContext.PayHeadTemplateDetails.FindAsync(guidPayHeadTemplateDetailId);

            return PayHeadTemplateDetail;

        }
        public async Task<PayHeadTemplateDetail> PayHeadTemplateDetailUpdate(PayHeadTemplateDetail payHeadTemplateDetail)
        {
            _SD_NemoDbContext.Entry(payHeadTemplateDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadTemplateDetail;
        }

        public async Task<bool> DeletePayHeadTemplateDetail(Guid guidPayHeadTemplateDetailId)
        {
            var payheadTemplateDetailToDelet = await _SD_NemoDbContext.PayHeadTemplateDetails.FirstOrDefaultAsync(x => x.PayHeadTemplateDetailsId == guidPayHeadTemplateDetailId);
            var result = _SD_NemoDbContext.PayHeadTemplateDetails.Remove(payheadTemplateDetailToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }






        /////EmployeeMonthlyPay...................x............................x......................x........................x





        public async Task<EmployeeMonthlyPay> CreateEmployeeMonthlyPay(EmployeeMonthlyPay employeeMonthlyPay)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeMonthlyPay);
            _SD_NemoDbContext.SaveChanges();
            return employeeMonthlyPay;
        }

        public List<EmployeeMonthlyPay> EmployeeMonthlyPayList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeMonthlyPays.ToList();
        }

        public async Task<EmployeeMonthlyPay> EmployeeMonthlyPayById(Guid guidEmployeeMonthlyPayId)
        {

            var EmployeeMonthlyPay = await _SD_NemoDbContext.EmployeeMonthlyPays.FindAsync(guidEmployeeMonthlyPayId);

            return EmployeeMonthlyPay;

        }
        public async Task<EmployeeMonthlyPay> EmployeeMonthlyPayUpdate(EmployeeMonthlyPay employeeMonthlyPay)
        {
            _SD_NemoDbContext.Entry(employeeMonthlyPay).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeMonthlyPay;
        }

        public async Task<bool> DeleteEmployeeMonthlyPay(Guid guidEmployeeMonthlyPayId)
        {
            var EmployeeMonthlyPayToDelet = await _SD_NemoDbContext.EmployeeMonthlyPays.FirstOrDefaultAsync(x => x.Id == guidEmployeeMonthlyPayId);
            var result = _SD_NemoDbContext.EmployeeMonthlyPays.Remove(EmployeeMonthlyPayToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        /////PayHeadDeduction...................x............................x......................x........................x





        public async Task<PayHeadDeduction> CreatePayHeadDeduction(PayHeadDeduction payHeadDeduction)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadDeduction);
            _SD_NemoDbContext.SaveChanges();
            return payHeadDeduction;
        }

        public List<PayHeadDeduction> PayHeadDeductionList()
        {
            var result = _SD_NemoDbContext;
            return result.PayHeadDeductions.ToList();
        }

        public async Task<PayHeadDeduction> PayHeadDeductionById(Guid guidEmployeeMonthlyPayId)
        {

            var payheadDeduction = await _SD_NemoDbContext.PayHeadDeductions.FindAsync(guidEmployeeMonthlyPayId);

            return payheadDeduction;

        }
        public async Task<PayHeadDeduction> PayHeadDeductionUpdate(PayHeadDeduction payHeadDeduction)
        {
            _SD_NemoDbContext.Entry(payHeadDeduction).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadDeduction;
        }

        public async Task<bool> DeletePayHeadDeduction(Guid guidEmployeeMonthlyPayId)
        {
            var payHeadDeductionToDelet = await _SD_NemoDbContext.PayHeadDeductions.FirstOrDefaultAsync(x => x.Id == guidEmployeeMonthlyPayId);
            var result = _SD_NemoDbContext.PayHeadDeductions.Remove(payHeadDeductionToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
