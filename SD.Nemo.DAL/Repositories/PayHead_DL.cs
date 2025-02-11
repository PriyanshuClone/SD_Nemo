using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
    public class PayHead_DL : IPayHead_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly ILogger<PayHead_DL> _logger;
        public PayHead_DL(SD_NemoDbContext SD_NemoDbContext , ILogger<PayHead_DL> logger)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
            _logger = logger;
        }
        public async Task<PayHead> CreatePayHeadCommon(PayHead payHead)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHead);
            _SD_NemoDbContext.SaveChanges();
            return payHead;
        }

        public async Task<PayHead> PayHeadCommanUpdate(PayHead payHead)
        {
            _SD_NemoDbContext.Entry(payHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHead;
        }

        //public async Task<List<PayHead>> PayHeadCommanById(Guid guidPayHeadId)
        //{

        //    return _SD_NemoDbContext.PayHeads.Where(x => x.PayHeadId == guidPayHeadId)
        //         .AsNoTracking()
        //        .Include(G => G.PayHeadGroup)
        //         .Include(ph => ph.PayHeadDetails).ThenInclude(S => S.PayHeadSlabs).ThenInclude(M => M.PayHeadSlabMappings).ThenInclude(H => H.PayHead)
        //        .Include(D => D.PayHeadDetails).ThenInclude(P => P.PayHeadCalculations).ThenInclude(G => G.PayHead).ThenInclude(Ph => Ph.PayHeadGroup).ToList();

        //}
        public async Task<List<PayHead>> PayHeadCommanById(Guid guidPayHeadId)
        {
            _logger.LogInformation("PayheadCommanId in DAl start here.....");
            var result = await _SD_NemoDbContext.PayHeads
                .Where(x => x.PayHeadId == guidPayHeadId)
                .AsNoTracking()
                .Select(ph => new PayHead
                {
                    PayHeadId = ph.PayHeadId,
                    SerialNumber = ph.SerialNumber,
                    PayHeadName = ph.PayHeadName,
                    PayHeadDisplayName = ph.PayHeadDisplayName,
                    PayHeadFrequency = ph.PayHeadFrequency,
                    PayHeadType = ph.PayHeadType,
                    EligibilityMaxSalaryLimit = ph.EligibilityMaxSalaryLimit,
                    EligibilityMinSalaryLimit = ph.EligibilityMinSalaryLimit,
                    MinSalaryAmt = ph.MinSalaryAmt,
                    MaxSalaryAmt = ph.MaxSalaryAmt,
                    PayHeadMaxAmount = ph.PayHeadMaxAmount,
                    IsIncludeInCTC = ph.IsIncludeInCTC,
                    IsOverrideAtCompanyLevel = ph.IsOverrideAtCompanyLevel,
                    PayHeadMaxSalaryAmountAsPerCompany = ph.PayHeadMaxSalaryAmountAsPerCompany,
                    IsOverrideAtEmployeeLevel = ph.IsOverrideAtEmployeeLevel,
                    PayHeadMaxSalaryAmountEmployee = ph.PayHeadMaxSalaryAmountEmployee,
                    Status = ph.Status,
                    PayHeadGroup = new PayHeadGroup
                    {
                        PayHeadGroupId = ph.PayHeadGroup.PayHeadGroupId,
                        SerialNumber = ph.PayHeadGroup.SerialNumber,
                        PayHeadGroupName = ph.PayHeadGroup.PayHeadGroupName,
                        RoundedOff = ph.PayHeadGroup.RoundedOff,
                        EffectiveDate = ph.PayHeadGroup.EffectiveDate,
                        Status = ph.PayHeadGroup.Status,
                    },
                    PayHeadDetails = ph.PayHeadDetails.Select(pd => new PayHeadDetail
                    {
                        PayHeadDetailId = pd.PayHeadDetailId,
                        CalculationType = pd.CalculationType,
                        PayHeadValue = pd.PayHeadValue,
                        PayHeadSlabs = pd.PayHeadSlabs.Select(slab => new PayHeadSlab

                        {
                            PayHeadSlabId = slab.PayHeadSlabId,
                            SlabCalculationType = slab.SlabCalculationType,
                            StartRange = slab.StartRange,
                            EndRange = slab.EndRange,
                            PayHeadSlabName = slab.PayHeadSlabName,
                            PayHeadSlabDisplayName = slab.PayHeadSlabDisplayName,
                            SlabValue = slab.SlabValue,
                            PayHeadSlabMappings = slab.PayHeadSlabMappings.Select(pm => new PayHeadSlabMapping
                            {
                                PayHeadSlabMappingId = pm.PayHeadSlabMappingId,
                                PayHeadSlabId = pm.PayHeadSlabId,
                                PayHeadId = pm.PayHeadId,
                                PayHead = new PayHead
                                {
                                    PayHeadId = pm.PayHead.PayHeadId,
                                    SerialNumber = pm.PayHead.SerialNumber,
                                    PayHeadName = pm.PayHead.PayHeadName,
                                    PayHeadDisplayName = pm.PayHead.PayHeadDisplayName,
                                    PayHeadFrequency = pm.PayHead.PayHeadFrequency,
                                    PayHeadType = pm.PayHead.PayHeadType,
                                    EligibilityMaxSalaryLimit = pm.PayHead.EligibilityMaxSalaryLimit,
                                    EligibilityMinSalaryLimit = pm.PayHead.EligibilityMinSalaryLimit,
                                    MinSalaryAmt = pm.PayHead.MinSalaryAmt,
                                    MaxSalaryAmt = pm.PayHead.MaxSalaryAmt,
                                    PayHeadMaxAmount = pm.PayHead.PayHeadMaxAmount,
                                    IsIncludeInCTC = pm.PayHead.IsIncludeInCTC,
                                    IsOverrideAtCompanyLevel = pm.PayHead.IsOverrideAtCompanyLevel,
                                    PayHeadMaxSalaryAmountAsPerCompany = pm.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                                    IsOverrideAtEmployeeLevel = pm.PayHead.IsOverrideAtEmployeeLevel,
                                    PayHeadMaxSalaryAmountEmployee = pm.PayHead.PayHeadMaxSalaryAmountEmployee,
                                    Status = pm.PayHead.Status
                                }
                            }).ToList()
                        }).ToList(),
                        PayHeadCalculations = pd.PayHeadCalculations.Select(pc => new PayHeadCalculation
                        {
                            PayHeadCalculationId = pc.PayHeadCalculationId,
                            PayHeadDetailId = pc.PayHeadDetail.PayHeadDetailId,
                            PayHead = pc.PayHead != null ? new PayHead
                            {
                                PayHeadId = pc.PayHead.PayHeadId,
                                SerialNumber = pc.PayHead.SerialNumber,
                                PayHeadName = pc.PayHead.PayHeadName,
                                PayHeadDisplayName = pc.PayHead.PayHeadDisplayName,
                                PayHeadFrequency = pc.PayHead.PayHeadFrequency,
                                PayHeadType = pc.PayHead.PayHeadType,
                                EligibilityMaxSalaryLimit = pc.PayHead.EligibilityMaxSalaryLimit,
                                EligibilityMinSalaryLimit = pc.PayHead.EligibilityMinSalaryLimit,
                                MinSalaryAmt = pc.PayHead.MinSalaryAmt,
                                MaxSalaryAmt = pc.PayHead.MaxSalaryAmt,
                                PayHeadMaxAmount = pc.PayHead.PayHeadMaxAmount,
                                IsIncludeInCTC = pc.PayHead.IsIncludeInCTC,
                                IsOverrideAtCompanyLevel = pc.PayHead.IsOverrideAtCompanyLevel,
                                PayHeadMaxSalaryAmountAsPerCompany = pc.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                                IsOverrideAtEmployeeLevel = pc.PayHead.IsOverrideAtEmployeeLevel,
                                PayHeadMaxSalaryAmountEmployee = pc.PayHead.PayHeadMaxSalaryAmountEmployee,
                                Status = pc.PayHead.Status,
                                PayHeadGroup = pc.PayHead.PayHeadGroup != null ? new PayHeadGroup
                                {
                                    PayHeadGroupId = pc.PayHead.PayHeadGroup.PayHeadGroupId,
                                    SerialNumber = pc.PayHead.PayHeadGroup.SerialNumber,
                                    PayHeadGroupName = pc.PayHead.PayHeadGroup.PayHeadGroupName,
                                    RoundedOff = pc.PayHead.PayHeadGroup.RoundedOff,
                                    EffectiveDate = pc.PayHead.PayHeadGroup.EffectiveDate,
                                    Status = pc.PayHead.PayHeadGroup.Status,
                                } : null
                            } : null
                        }).ToList()
                    }).ToList()
                }).ToListAsync();
            _logger.LogInformation("PayheadCommanId in DAl end here.....");
            return result;
        }
    }

    }

