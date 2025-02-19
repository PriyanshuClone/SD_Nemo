using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class PayRoll_DL : IPayRoll_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly ILogger<PayRoll_DL> _logger;
        public PayRoll_DL(SD_NemoDbContext SD_NemoDbContext , ILogger<PayRoll_DL> logger)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
            _logger = logger;
        }
        public async Task<PayHead> CreatePayHead(PayHead payHead)
        {
            _logger.LogInformation("Entering CreatePayHead  in DAl from the database.{PayHead}", payHead);
            var result = await _SD_NemoDbContext.AddAsync(payHead);
            _SD_NemoDbContext.SaveChanges();
            _logger.LogInformation("Existing CreatePayHead  in DAl from the database.{result}", result);

            return payHead;
        }

        public List<PayHead> PayHeadList()
        {
            _logger.LogInformation("PayHeadList in DAl start here..");
            var result = _SD_NemoDbContext;

            _logger.LogInformation("PayHeadList in DAl end here with Response{result}..", result);
            return result.PayHeads.ToList();
        }

        public async Task<PayHead> PayHeadById(Guid guidPayHeadId)
        {

            _logger.LogInformation("PayHeadById in DAl start here..{guidPayHeadId}", guidPayHeadId);

            var PayHeaddto = await _SD_NemoDbContext.PayHeads.FindAsync(guidPayHeadId);

            _logger.LogInformation("PayHeadById in DAl end here with Response{PayHeaddto}..", PayHeaddto);

            return PayHeaddto;

        }
        public async Task<PayHead> PayHeadUpdate(PayHead payHead)
        {
            _logger.LogInformation("PayHeadUpdate in DAl start here. with Request.{payHead}", payHead);

            _SD_NemoDbContext.Entry(payHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("PayHeadUpdate in DAl end here with Response{PayHeaddto}..", payHead);

            return payHead;
        }

        public async Task<bool> DeletePayHead(Guid guidPayHeadId)
        {

            _logger.LogInformation("DeletePayHead in DAl start here. with Request.{guidPayHeadId}", guidPayHeadId);

            var payheadToDelet = await _SD_NemoDbContext.PayHeads.FirstOrDefaultAsync(x => x.PayHeadId == guidPayHeadId);
            var result = _SD_NemoDbContext.PayHeads.Remove(payheadToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DeletePayHead in DAl end here with Response{result}..", result);

            return true;
        }


        ///payheaaddetail......................x.......................x....................x.............................x...............................x...........x


        public async Task<PayHeadDetail> CreatePayHeadDetail(PayHeadDetail payHeadDetail)
        {
            _logger.LogInformation("CreatePayHeadDetail in DAl start here. with Request.{payHeadDetail}", payHeadDetail);

            var result = await _SD_NemoDbContext.AddAsync(payHeadDetail);
            _SD_NemoDbContext.SaveChanges();

            _logger.LogInformation("CreatePayHeadDetail in DAl start here. with Response.{payHeadDetail}", payHeadDetail);

            return payHeadDetail;
        }

        public List<PayHeadDetail> PayHeadDetailList()
        {
            _logger.LogInformation("PayHeadDetailList in DAl start here");
            var result = _SD_NemoDbContext;

            _logger.LogInformation("PayHeadDetailList in DAl end here with Response{result}", result);

            return result.PayHeadDetails.Include(P => P.PayHead).ToList();
        }

        public async Task<PayHeadDetail> PayHeadDetailById(Guid guidPayHeadDetailId)
        {
            _logger.LogInformation("PayHeadDetailById in DAl start here ...");
            var PayHeadDetail = await _SD_NemoDbContext.PayHeadDetails.FindAsync(guidPayHeadDetailId);
            _logger.LogInformation("PayHeadDetailById in DAl end here.. ");

            return PayHeadDetail;

        }
        public async Task<PayHeadDetail> PayHeadDetailUpdate(PayHeadDetail payHeadDetail)
        {
            _logger.LogInformation("PayHeadDetailUpdate in DAl start here ...");

            _SD_NemoDbContext.Entry(payHeadDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("PayHeadDetailUpdate in DAl end here ...");

            return payHeadDetail;
        }

        public async Task<bool> DeletePayHeadDetail(Guid guidPayHeadDetailId)
        {
            _logger.LogInformation("DeletePayHeadDetail in DAl start here ...");

            var payHeadDetailToDelet = await _SD_NemoDbContext.PayHeads.FirstOrDefaultAsync(x => x.PayHeadId == guidPayHeadDetailId);
            var result = _SD_NemoDbContext.PayHeads.Remove(payHeadDetailToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DeletePayHeadDetail in DAl end here ...");

            return true;
        }

        //payheadcalcuation..............x........................x.......................x..................................x.............................x

        public async Task<List<PayHead>> PayHeadCommanList()
        {
            _logger.LogInformation("PayHeadCommanListAsync in DAL start here ...");
            var result = await _SD_NemoDbContext.PayHeads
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
                            PayHeadSlabMappings = slab.PayHeadSlabMappings.Select(map => new PayHeadSlabMapping
                            {
                                PayHeadSlabMappingId = map.PayHeadSlabMappingId,
                                PayHeadSlabId = map.PayHeadSlabId,
                                PayHeadId = map.PayHeadId,
                                PayHead = new PayHead
                                {
                                    PayHeadId = map.PayHead.PayHeadId,
                                    SerialNumber = map.PayHead.SerialNumber,
                                    PayHeadName = map.PayHead.PayHeadName,
                                    PayHeadDisplayName = map.PayHead.PayHeadDisplayName,
                                    PayHeadFrequency = map.PayHead.PayHeadFrequency,
                                    PayHeadType = map.PayHead.PayHeadType,
                                    EligibilityMaxSalaryLimit = map.PayHead.EligibilityMaxSalaryLimit,
                                    EligibilityMinSalaryLimit = map.PayHead.EligibilityMinSalaryLimit,
                                    MinSalaryAmt = map.PayHead.MinSalaryAmt,
                                    MaxSalaryAmt = map.PayHead.MaxSalaryAmt,
                                    PayHeadMaxAmount = map.PayHead.PayHeadMaxAmount,
                                    IsIncludeInCTC = map.PayHead.IsIncludeInCTC,
                                    IsOverrideAtCompanyLevel = map.PayHead.IsOverrideAtCompanyLevel,
                                    PayHeadMaxSalaryAmountAsPerCompany = map.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                                    IsOverrideAtEmployeeLevel = map.PayHead.IsOverrideAtEmployeeLevel,
                                    PayHeadMaxSalaryAmountEmployee = map.PayHead.PayHeadMaxSalaryAmountEmployee,
                                    Status = map.PayHead.Status
                                }
                            }).ToList()
                        }).ToList(),

                        PayHeadCalculations = pd.PayHeadCalculations.Select(calc => new PayHeadCalculation
                        {
                            PayHeadCalculationId = calc.PayHeadCalculationId,
                            PayHeadDetailId = calc.PayHeadDetail.PayHeadDetailId,
                            PayHead = calc.PayHead != null ? new PayHead
                            {
                                PayHeadId = calc.PayHead.PayHeadId,
                                SerialNumber = calc.PayHead.SerialNumber,
                                PayHeadName = calc.PayHead.PayHeadName,
                                PayHeadDisplayName = calc.PayHead.PayHeadDisplayName,
                                PayHeadFrequency = calc.PayHead.PayHeadFrequency,
                                PayHeadType = calc.PayHead.PayHeadType,
                                EligibilityMaxSalaryLimit = calc.PayHead.EligibilityMaxSalaryLimit,
                                EligibilityMinSalaryLimit = calc.PayHead.EligibilityMinSalaryLimit,
                                MinSalaryAmt = calc.PayHead.MinSalaryAmt,
                                MaxSalaryAmt = calc.PayHead.MaxSalaryAmt,
                                PayHeadMaxAmount = calc.PayHead.PayHeadMaxAmount,
                                IsIncludeInCTC = calc.PayHead.IsIncludeInCTC,
                                IsOverrideAtCompanyLevel = calc.PayHead.IsOverrideAtCompanyLevel,
                                PayHeadMaxSalaryAmountAsPerCompany = calc.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                                IsOverrideAtEmployeeLevel = calc.PayHead.IsOverrideAtEmployeeLevel,
                                PayHeadMaxSalaryAmountEmployee = calc.PayHead.PayHeadMaxSalaryAmountEmployee,
                                Status = calc.PayHead.Status,
                                PayHeadGroup = calc.PayHead.PayHeadGroup != null ? new PayHeadGroup
                                {
                                    PayHeadGroupId = calc.PayHead.PayHeadGroup.PayHeadGroupId,
                                    SerialNumber = calc.PayHead.PayHeadGroup.SerialNumber,
                                    PayHeadGroupName = calc.PayHead.PayHeadGroup.PayHeadGroupName,
                                    RoundedOff = calc.PayHead.PayHeadGroup.RoundedOff,
                                    EffectiveDate = calc.PayHead.PayHeadGroup.EffectiveDate,
                                    Status = calc.PayHead.PayHeadGroup.Status,
                                } : null
                            } : null

                        }).ToList()
                    }).ToList()
                })
                .ToListAsync(); 
            _logger.LogInformation("PayHeadCommanListAsync in DAL end here ...");
            return result;
        }






        /// Payheadtemplate................x................................x.......................x


        public async Task<PayHeadTemplate> CreatePayHeadTemplateCommon(PayHeadTemplate payHeadTemplate)
        {
            Log.Information("Entering CreatePayHeadTemplateCommon in DatabaseLayer:{PayHeadTemplate}", payHeadTemplate);
            var result = await _SD_NemoDbContext.AddAsync(payHeadTemplate);
            _SD_NemoDbContext.SaveChanges();
            Log.Information("exiting CreatePayHeadTemplateCommon in DatabaseLayer:{PayHeadTemplate}", payHeadTemplate );
            return payHeadTemplate;
        }

        public async Task<List<PayHeadTemplate>> GetPayHeadTemplateIdsAndNames()
        {
            var result = await _SD_NemoDbContext.PayHeadTemplates
                         .Select(t => new PayHeadTemplate { PayHeadTemplateId = t.PayHeadTemplateId, PayHeadTemplateName = t.PayHeadTemplateName })
                         .ToListAsync();
            return result;
        }

        //public List<PayHeadTemplate> PayHeadTemplateCommanById(Guid PayHeadTemplateId)
        //{
        //    return _SD_NemoDbContext.PayHeadTemplates.Where(x => x.PayHeadTemplateId == PayHeadTemplateId)
        //       .Include(T => T.PayHeadTemplateMappings).ThenInclude(Pm => Pm.PayHead).ThenInclude(D => D.PayHeadGroup)
        //       .Include(T => T.PayHeadTemplateMappings).ThenInclude(Pm => Pm.PayHead).ThenInclude(Pd => Pd.PayHeadDetails)
        //       .ThenInclude(S => S.PayHeadSlabs).ThenInclude(M => M.PayHeadSlabMappings).ThenInclude(H => H.PayHead)
        //       .Include(T => T.PayHeadTemplateMappings)
        //       .ThenInclude(H => H.PayHeadTemplateDetails).ThenInclude(P => P.PayHead).ThenInclude(C => C.PayHeadGroup)
        //       .ToList();
        //}


        public async Task<List<PayHeadTemplate>> PayHeadTemplateCommanById(Guid PayHeadTemplateId)
        {
            var result = await _SD_NemoDbContext.PayHeadTemplates
                .Where(x => x.PayHeadTemplateId == PayHeadTemplateId)
                .Select(T => new PayHeadTemplate
                {
                    PayHeadTemplateId = T.PayHeadTemplateId,
                    SerialNumber = T.SerialNumber,
                    PayHeadTemplateName = T.PayHeadTemplateName,
                    PayHeadTemplateDescription = T.PayHeadTemplateDescription,
                    Status = T.Status,
                    PayHeadTemplateMappings = T.PayHeadTemplateMappings.Select(pm => new PayHeadTemplateMapping
                    {
                        PayHeadTemplateMappingId = pm.PayHeadTemplateMappingId,
                        PayHeadCalculationBasedOnFixedOrPercent = pm.PayHeadCalculationBasedOnFixedOrPercent,
                        PayHeadValue = pm.PayHeadValue,
                        PayHeadId = pm.PayHeadId,
                        PayHeadTemplateId = pm.PayHeadTemplateId,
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
                            Status = pm.PayHead.Status,
                            PayHeadGroup = new PayHeadGroup
                            {
                                PayHeadGroupId = pm.PayHead.PayHeadGroup.PayHeadGroupId,
                                SerialNumber = pm.PayHead.PayHeadGroup.SerialNumber,
                                PayHeadGroupName = pm.PayHead.PayHeadGroup.PayHeadGroupName,
                                RoundedOff = pm.PayHead.PayHeadGroup.RoundedOff,
                                EffectiveDate = pm.PayHead.PayHeadGroup.EffectiveDate,
                                Status = pm.PayHead.PayHeadGroup.Status
                            },
                            PayHeadDetails = pm.PayHead.PayHeadDetails.Select(Pd => new PayHeadDetail
                            {
                                PayHeadDetailId = Pd.PayHeadDetailId,
                                CalculationType = Pd.CalculationType,
                                PayHeadValue = Pd.PayHeadValue,
                                PayHeadSlabs = Pd.PayHeadSlabs.Select(S => new PayHeadSlab
                                {
                                    PayHeadSlabId = S.PayHeadSlabId,
                                    SlabCalculationType = S.SlabCalculationType,
                                    StartRange = S.StartRange,
                                    EndRange = S.EndRange,
                                    PayHeadSlabName = S.PayHeadSlabName,
                                    PayHeadSlabDisplayName = S.PayHeadSlabDisplayName,
                                    SlabValue = S.SlabValue,
                                    PayHeadSlabMappings = S.PayHeadSlabMappings.Select(M => new PayHeadSlabMapping
                                    {
                                        PayHeadSlabMappingId = M.PayHeadSlabMappingId,
                                        PayHeadId = M.PayHeadId
                                    }).ToList()
                                }).ToList()
                            }).ToList()
                        },
                        PayHeadTemplateDetails = pm.PayHeadTemplateDetails.Select(Pd => new PayHeadTemplateDetail
                        {
                            PayHeadTemplateDetailsId = Pd.PayHeadTemplateDetailsId,
                            Status = Pd.Status,
                            PayHeadTemplateId = Pd.PayHeadTemplateId,
                            PayHeadTemplateMappingId = Pd.PayHeadTemplateMappingId,
                            PayHeadId = Pd.PayHeadId,
                            CustomFormulaId = Pd.CustomFormulaId
                        }).ToList()
                    }).ToList()
                }).ToListAsync();
            var groupedResult = result
             .SelectMany(t => t.PayHeadTemplateMappings)
             .GroupBy(pmt => new { pmt.PayHead.PayHeadGroup.PayHeadGroupName, pmt.PayHead.SerialNumber, pmt.PayHead.PayHeadName })
                    .Select(g => new
                    {
                        PayHeadGroupName = g.Key,
                        SerialNumber = g.Key,
                        PayHeadName = g.Key,
                        PayHeadTemplates = g.ToList()
                    })
                    .ToList();
            return result;
        }


        public async Task<List<PayHeadTemplate>> PayHeadTemplateListCommon()
        {
            var result = await _SD_NemoDbContext.PayHeadTemplates
                .AsNoTracking()
                .Select(t => new PayHeadTemplate
                {
                    PayHeadTemplateId = t.PayHeadTemplateId,
                    SerialNumber = t.SerialNumber,
                    PayHeadTemplateName = t.PayHeadTemplateName,
                    Status = t.Status,
                    PayHeadTemplateMappings = t.PayHeadTemplateMappings.Select(pmt => new PayHeadTemplateMapping
                    {
                        PayHeadTemplateMappingId = pmt.PayHeadTemplateMappingId,
                        PayHeadCalculationBasedOnFixedOrPercent = pmt.PayHeadCalculationBasedOnFixedOrPercent,
                        PayHeadValue = pmt.PayHeadValue,
                        PayHead = new PayHead
                        {
                            PayHeadId = pmt.PayHead.PayHeadId,
                            PayHeadName = pmt.PayHead.PayHeadName,
                            SerialNumber = pmt.PayHead.SerialNumber,
                            PayHeadDisplayName = pmt.PayHead.PayHeadDisplayName,
                            PayHeadFrequency = pmt.PayHead.PayHeadFrequency,
                            PayHeadType = pmt.PayHead.PayHeadType,
                            EligibilityMaxSalaryLimit = pmt.PayHead.EligibilityMaxSalaryLimit,
                            EligibilityMinSalaryLimit = pmt.PayHead.EligibilityMinSalaryLimit,
                            MinSalaryAmt = pmt.PayHead.MinSalaryAmt,
                            MaxSalaryAmt = pmt.PayHead.MaxSalaryAmt,
                            PayHeadMaxAmount = pmt.PayHead.PayHeadMaxAmount,
                            IsIncludeInCTC = pmt.PayHead.IsIncludeInCTC,
                            IsOverrideAtCompanyLevel = pmt.PayHead.IsOverrideAtCompanyLevel,
                            PayHeadMaxSalaryAmountAsPerCompany = pmt.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                            IsOverrideAtEmployeeLevel = pmt.PayHead.IsOverrideAtEmployeeLevel,
                            PayHeadMaxSalaryAmountEmployee = pmt.PayHead.PayHeadMaxSalaryAmountEmployee,
                            Status = pmt.PayHead.Status,
                            PayHeadGroup = new PayHeadGroup
                            {
                                PayHeadGroupId = pmt.PayHead.PayHeadGroup.PayHeadGroupId,
                                PayHeadGroupName = pmt.PayHead.PayHeadGroup.PayHeadGroupName,
                                SerialNumber = pmt.PayHead.PayHeadGroup.SerialNumber,
                                RoundedOff = pmt.PayHead.PayHeadGroup.RoundedOff,
                                EffectiveDate = pmt.PayHead.PayHeadGroup.EffectiveDate,
                            },
                            PayHeadDetails = pmt.PayHead.PayHeadDetails.Select(pd => new PayHeadDetail
                            {
                                PayHeadDetailId = pd.PayHeadDetailId,
                                CalculationType = pd.CalculationType,
                                PayHeadValue = pd.PayHeadValue,

                                PayHeadSlabs = pd.PayHeadSlabs.Select(s => new PayHeadSlab
                                {
                                    PayHeadSlabId = s.PayHeadSlabId,
                                    SlabCalculationType = s.SlabCalculationType,
                                    StartRange = s.StartRange,
                                    EndRange = s.EndRange,
                                    PayHeadSlabName = s.PayHeadSlabName,
                                    PayHeadSlabDisplayName = s.PayHeadSlabDisplayName,
                                    SlabValue = s.SlabValue,
                                    PayHeadSlabMappings = s.PayHeadSlabMappings.Select(sm => new PayHeadSlabMapping
                                    {
                                        PayHeadSlabMappingId = sm.PayHeadSlabMappingId,
                                        PayHeadSlabId = sm.PayHeadSlabId,
                                        PayHeadId = sm.PayHeadId,
                                        PayHead = new PayHead
                                        {
                                            PayHeadId = sm.PayHead.PayHeadId,
                                            PayHeadName = sm.PayHead.PayHeadName,
                                            SerialNumber = sm.PayHead.SerialNumber,
                                            PayHeadDisplayName = sm.PayHead.PayHeadDisplayName,
                                            PayHeadFrequency = sm.PayHead.PayHeadFrequency,
                                            PayHeadType = sm.PayHead.PayHeadType,
                                            EligibilityMaxSalaryLimit = sm.PayHead.EligibilityMaxSalaryLimit,
                                            EligibilityMinSalaryLimit = sm.PayHead.EligibilityMinSalaryLimit,
                                            MinSalaryAmt = sm.PayHead.MinSalaryAmt,
                                            MaxSalaryAmt = sm.PayHead.MaxSalaryAmt,
                                            PayHeadMaxAmount = sm.PayHead.PayHeadMaxAmount,
                                            IsIncludeInCTC = sm.PayHead.IsIncludeInCTC,
                                            IsOverrideAtCompanyLevel = sm.PayHead.IsOverrideAtCompanyLevel,
                                            PayHeadMaxSalaryAmountAsPerCompany = sm.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                                            IsOverrideAtEmployeeLevel = sm.PayHead.IsOverrideAtEmployeeLevel,
                                            PayHeadMaxSalaryAmountEmployee = sm.PayHead.PayHeadMaxSalaryAmountEmployee,
                                            Status = sm.PayHead.Status,
                                        }
                                    }).ToList()
                                }).ToList()
                            }).ToList()
                        },
                        PayHeadTemplateDetails = pmt.PayHeadTemplateDetails.Select(ptd => new PayHeadTemplateDetail
                        {
                            PayHeadTemplateDetailsId = ptd.PayHeadTemplateDetailsId,
                            PayHeadTemplateId = ptd.PayHeadTemplateId,
                            PayHeadTemplateMappingId = ptd.PayHeadTemplateMappingId,
                            PayHead = new PayHead
                            {
                                PayHeadId = ptd.PayHead.PayHeadId,
                                PayHeadName = ptd.PayHead.PayHeadName,
                                SerialNumber = ptd.PayHead.SerialNumber,
                                PayHeadDisplayName = ptd.PayHead.PayHeadDisplayName,
                                PayHeadFrequency = ptd.PayHead.PayHeadFrequency,
                                PayHeadType = ptd.PayHead.PayHeadType,
                                EligibilityMaxSalaryLimit = ptd.PayHead.EligibilityMaxSalaryLimit,
                                EligibilityMinSalaryLimit = ptd.PayHead.EligibilityMinSalaryLimit,
                                MinSalaryAmt = ptd.PayHead.MinSalaryAmt,
                                MaxSalaryAmt = ptd.PayHead.MaxSalaryAmt,
                                PayHeadMaxAmount = ptd.PayHead.PayHeadMaxAmount,
                                IsIncludeInCTC = ptd.PayHead.IsIncludeInCTC,
                                IsOverrideAtCompanyLevel = ptd.PayHead.IsOverrideAtCompanyLevel,
                                PayHeadMaxSalaryAmountAsPerCompany = ptd.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                                IsOverrideAtEmployeeLevel = ptd.PayHead.IsOverrideAtEmployeeLevel,
                                PayHeadMaxSalaryAmountEmployee = ptd.PayHead.PayHeadMaxSalaryAmountEmployee,
                                Status = ptd.PayHead.Status,
                                PayHeadGroup = new PayHeadGroup
                                {
                                    PayHeadGroupId = ptd.PayHead.PayHeadGroup.PayHeadGroupId,
                                    PayHeadGroupName = ptd.PayHead.PayHeadGroup.PayHeadGroupName,
                                    SerialNumber = ptd.PayHead.PayHeadGroup.SerialNumber,
                                    RoundedOff = ptd.PayHead.PayHeadGroup.RoundedOff,
                                    EffectiveDate = ptd.PayHead.PayHeadGroup.EffectiveDate,
                                }
                            }
                        }).ToList()
                    }).ToList()
                })
                .ToListAsync();

            // **Grouping Logic**
            //var groupedResult = result
            //    .SelectMany(t => t.PayHeadTemplateMappings)
            //    .GroupBy(pmt => new
            //    {
            //        pmt.PayHead.PayHeadGroup.PayHeadGroupName,
            //        pmt.PayHead.SerialNumber,
            //        pmt.PayHead.PayHeadName
            //    })
            //    .Select(g => new PayHeadTemplate
            //    {
            //        PayHeadTemplateId = g.First().PayHeadTemplateId,
            //        //PayHeadTemplateName = g.First().PayHeadTemplate.PayHeadTemplateName,
            //        PayHeadTemplateMappings = g.ToList()
            //    })
            //    .ToList();


            var groupedResult = result
             .SelectMany(t => t.PayHeadTemplateMappings)
             .GroupBy(pmt => new { pmt.PayHead.PayHeadGroup.PayHeadGroupName, pmt.PayHead.SerialNumber, pmt.PayHead.PayHeadName })

                    .Select(g => new
                    {
                        PayHeadGroupName = g.Key,
                        SerialNumber = g.Key,
                        PayHeadName = g.Key,
                        PayHeadTemplates = g.ToList()
                    })
                    .ToList();


            return result;
        }




        public List<PayHeadTemplate> PayHeadTemplateList(Guid PayheadtemplateId)
        {
           
            var result = _SD_NemoDbContext;
            return result.PayHeadTemplates.Where(X => X.PayHeadTemplateId == PayheadtemplateId).ToList();
            //  .Include(M => M.PayHeadTemplateMappings)
            //  .ThenInclude(D => D.PayHeadTemplateDetails).ThenInclude(P => P.PayHead).ToList();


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
        //PayHeadTemplateMappingCommon..................x............................x......................x........................x

        public async Task<List<PayHeadTemplateMapping>> CreatePayHeadTemplateCommon(List<PayHeadTemplateMapping> payHeadTemplateMappings)
        {
            foreach (var Data in payHeadTemplateMappings)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return payHeadTemplateMappings;
        }

        public async Task<PayHeadTemplateMapping> CreatePayHeadTemplateonUpdate(PayHeadTemplateMapping payHeadTemplateMappings)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadTemplateMappings);
            _SD_NemoDbContext.SaveChanges();
            return payHeadTemplateMappings;
        }


        public async Task<PayHeadTemplateMapping> PayHeadTemplateUpdate(PayHeadTemplateMapping payHeadTemplateMappings)
        {
       
          _SD_NemoDbContext.Entry(payHeadTemplateMappings).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadTemplateMappings;


        }

        public List<PayHeadTemplateMapping> PayHeadTemplateMappingList(Guid PayheadtemplateId)
        {

            var result = _SD_NemoDbContext;
            return result.PayHeadTemplateMappings.Where(X => X.PayHeadTemplateId == PayheadtemplateId).ToList();
            //  .Include(D => D.PayHeadTemplateDetails).ThenInclude(P => P.PayHead).ToList();


        }



        public async Task<bool> DeletePayHeadTemplateMapping(Guid guidPayHeadTemplateMappingId)
        {
            var payheadTemplateMappingToDelet = await _SD_NemoDbContext.PayHeadTemplateMappings.FirstOrDefaultAsync(x => x.PayHeadTemplateMappingId == guidPayHeadTemplateMappingId);
            
            var result = _SD_NemoDbContext.PayHeadTemplateMappings.Remove(payheadTemplateMappingToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




        /////PayHeadTemplateDetailCommon..................x............................x......................x........................x

        public async Task<List<PayHeadTemplateDetail>> CreatePayHeadTemplateCommon(List<PayHeadTemplateDetail> payHeadTemplateDetailList)
        {
            foreach(var Data in payHeadTemplateDetailList )
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }
         
            return payHeadTemplateDetailList;
        }

        public async Task<PayHeadTemplateDetail> CreatePayHeadTemplateonUpdate(PayHeadTemplateDetail payHeadTemplateDetailList)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadTemplateDetailList);
            _SD_NemoDbContext.SaveChanges();
            return payHeadTemplateDetailList;
        }



        //public List<PayHeadTemplateDetail> PayHeadTemplateDetailList()
        //{
        //    //var result = _SD_NemoDbContext;
        //    return _SD_NemoDbContext.PayHeadTemplateDetails.ToList();
        //}


        public List<PayHeadTemplateDetail> PayHeadTemplateDetailList()
        {
            var result = _SD_NemoDbContext.PayHeadTemplateDetails
                .Include(t => t.PayHeadTemplate)
                .Include(h => h.PayHead).ThenInclude(G => G.PayHeadGroup)
                .Include(pm => pm.PayHeadTemplateMapping).ThenInclude(P => P.PayHead)
                .Include(C => C.CustomFormula)

                // .Where(x => (x.PayHeadTemplateId != null || x.PayHeadId != null || x.PayHeadTemplateMappingId != null))
                .ToList();

            return result;
        }


        public async Task<PayHeadTemplateDetail> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId)
        {

            var PayHeadTemplateDetaildto = await _SD_NemoDbContext.PayHeadTemplateDetails.Include(H => H.PayHead).Include(C => C.CustomFormula).Include(Pm =>Pm.PayHeadTemplateMapping).ThenInclude(Ph => Ph.PayHead).FirstOrDefaultAsync(X => X.PayHeadTemplateDetailsId == guidPayHeadTemplateDetailId);

            return PayHeadTemplateDetaildto;

        }

        public async Task<PayHeadTemplateDetail> PayHeadTemplateUpdate(PayHeadTemplateDetail payHeadTemplateDetail)
        {
            _SD_NemoDbContext.Entry(payHeadTemplateDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadTemplateDetail;


        }
        //PayheadGroupComman....................x.........................................x.....................................x................x


        //public  List<PayHeadGroup> PayHeadGroupCommanList()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.PayHeadGroups.Include(C => C.PayHeadGroupMappings).ThenInclude(Cb => Cb.companyBranch).ToList();
        //}


        public  async Task<List<PayHeadGroup>> PayHeadGroupCommanList()
        {
            _logger.LogInformation("PayHeadGroupCommanListAsync in DAL start here ...");

            var result =   await _SD_NemoDbContext.PayHeadGroups
                .AsNoTracking()
                .Select(pg => new PayHeadGroup
                {
                    PayHeadGroupId = pg.PayHeadGroupId,
                    SerialNumber = pg.SerialNumber,
                    PayHeadGroupName = pg.PayHeadGroupName,
                    RoundedOff = pg.RoundedOff,
                    EffectiveDate = pg.EffectiveDate,
                    Status = pg.Status,
                    PayHeadGroupMappings = pg.PayHeadGroupMappings.Select(pm => new PayHeadGroupMapping
                    {
                        PayHeadGroupMappingId = pm.PayHeadGroupMappingId,
                        PayHeadGroupId = pm.PayHeadGroupId,
                        CompanyBranchId = pm.CompanyBranchId,
                        Status = pm.Status,
                        companyBranch = new CompanyBranch
                        {
                            Id = pm.companyBranch.Id,
                            CurrencyId = pm.companyBranch.CurrencyId,
                            CompanyId = pm.companyBranch.CompanyId,
                            CompanyBranchName = pm.companyBranch.CompanyBranchName,
                            Status = pm.companyBranch.Status,
                        }
                    }).ToList()
                })
                .ToListAsync();
            _logger.LogInformation("PayHeadGroupCommanListAsync in DAL end here ...");
            return result;
        }


        //public async Task<PayHeadGroup> PayHeadGroupCommanListByID(Guid guidpayHeadGroupBylId)
        //{

        //    var payHeadGroup = await _SD_NemoDbContext.PayHeadGroups.Include(P => P.PayHeadGroupMappings).ThenInclude(C => C.companyBranch).FirstOrDefaultAsync(x => x.PayHeadGroupId == guidpayHeadGroupBylId);

        //    return payHeadGroup;

        //}


        public async Task<PayHeadGroup> PayHeadGroupCommanListByID(Guid guidpayHeadGroupBylId)
        { 
            var payHeadGroup = await _SD_NemoDbContext.PayHeadGroups
                .Where(x => x.PayHeadGroupId == guidpayHeadGroupBylId)
                .Select(pg => new PayHeadGroup
                {
                    PayHeadGroupId = pg.PayHeadGroupId,
                    SerialNumber = pg.SerialNumber,
                    PayHeadGroupName = pg.PayHeadGroupName,
                    RoundedOff = pg.RoundedOff,
                    EffectiveDate = pg.EffectiveDate,
                    Status = pg.Status,
                    PayHeadGroupMappings = pg.PayHeadGroupMappings.Select(pm => new PayHeadGroupMapping
                    {
                        PayHeadGroupMappingId = pm.PayHeadGroupMappingId,
                        PayHeadGroupId = pm.PayHeadGroupId,
                        CompanyBranchId = pm.CompanyBranchId,
                        Status = pm.Status,
                        companyBranch = new CompanyBranch
                        {
                            Id = pm.companyBranch.Id,
                            CurrencyId = pm.companyBranch.CurrencyId,
                            CompanyId = pm.companyBranch.CompanyId,
                            CompanyBranchName = pm.companyBranch.CompanyBranchName,
                            Status = pm.companyBranch.Status,
                        }
                    }).ToList()
                }) .FirstOrDefaultAsync();
            return payHeadGroup;
        }












        // PayHeadGroupMapping............................x.......................................x.................................x...............................x...................................x

        public async Task<PayHeadGroupMapping> CreatePayHeadGroupMappingDto(PayHeadGroupMapping payHeadGroupMapping)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadGroupMapping);
            _SD_NemoDbContext.SaveChanges();
            return payHeadGroupMapping;
        }

        public List<PayHeadGroupMapping> PayHeadGroupMappingList()
        {
            var result = _SD_NemoDbContext;
            return result.PayHeadGroupMappings.Include(C => C.PayHeadGroup).Include(Cb => Cb.companyBranch).ToList(); 
        }

        public async Task<PayHeadGroupMapping> payHeadGroupMappingDtoById(Guid guidpayHeadGroupMappingBylId)
        {

            var payHeadGroupMapping = await _SD_NemoDbContext.PayHeadGroupMappings.Include(C => C.companyBranch).Include(P => P.PayHeadGroup).FirstOrDefaultAsync(x => x.PayHeadGroupMappingId == guidpayHeadGroupMappingBylId);

            return payHeadGroupMapping;

        }
        public async Task<PayHeadGroupMapping> PayHeadGroupMappingDtoUpdate(PayHeadGroupMapping payHeadGroupMapping)
        {
            _SD_NemoDbContext.Entry(payHeadGroupMapping).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadGroupMapping;
        }

        public async Task<PayHeadGroupMapping> PayHeadGroupUpdate(PayHeadGroupMapping payHeadGroupMapping)
        {
            _SD_NemoDbContext.Entry(payHeadGroupMapping).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadGroupMapping;
        }

        public async Task<bool> DeletepayHeadGroupMapping(Guid guidpayHeadGroupMappingBylId)
        {
            var payHeadGroupMappingToDelet = await _SD_NemoDbContext.PayHeadGroupMappings.FirstOrDefaultAsync(x => x.PayHeadGroupMappingId == guidpayHeadGroupMappingBylId);
            var result = _SD_NemoDbContext.PayHeadGroupMappings.Remove(payHeadGroupMappingToDelet);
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



        /////PayHeadGroup...................x............................x......................x........................x





        public async Task<PayHeadGroup> CreatePayHeadGroup(PayHeadGroup payHeadGroup)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadGroup);
            _SD_NemoDbContext.SaveChanges();
            return payHeadGroup;
        }

        public List<PayHeadGroup> PayHeadGroupList()
        {
            var result = _SD_NemoDbContext;
            return result.PayHeadGroups.ToList();
        }

        public async Task<PayHeadGroup> PayHeadGroupById(Guid guidPayHeadGroupById)
        {

            var payheadDeduction = await _SD_NemoDbContext.PayHeadGroups.FindAsync(guidPayHeadGroupById);

            return payheadDeduction;

        }
        public async Task<PayHeadGroup> PayHeadGroupUpdate(PayHeadGroup payHeadGroup)
        {
            _SD_NemoDbContext.Entry(payHeadGroup).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadGroup;
        }

        public async Task<bool> DeletePayHeadGroup(Guid guidPayHeadGroupById)
        {
            var payHeadGroupToDelet = await _SD_NemoDbContext.PayHeadGroups.FirstOrDefaultAsync(x => x.PayHeadGroupId == guidPayHeadGroupById);
            var result = _SD_NemoDbContext.PayHeadGroups.Remove(payHeadGroupToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // EmployeeEsiDetails...............x..........................x.....................x..........................x........................x........................x...............x

      

        public async Task<EmployeeEsiDetail> CreateEmployeeEsiDetail(EmployeeEsiDetail employeeEsiDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeEsiDetail);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeEsiDetail;
        }

        public List<EmployeeEsiDetail> EmployeeEsiDetailsList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeEsiDetails.ToList();
        }

        //public async Task<EmployeeEsiDetail> EmployeeEsiDetailsById(Guid EmployeeID)
        //{
        //    var result = await _SD_NemoDbContext.EmployeeEsiDetails
        //       .FirstOrDefaultAsync(x => x.EmployeeId == EmployeeID);
        //      //  .FindAsync(EmployeeID);
        //    return result;
        //}

        public List<EmployeeEsiDetail> EmployeeEsiDetailsById(Guid EmployeeId)
        {
            var employeeEsiDetail = _SD_NemoDbContext.EmployeeEsiDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeeEsiDetail;
        }

        public async Task<EmployeeEsiDetail> EmployeeEsiDetailUpdate(EmployeeEsiDetail employeeEsiDetail)
        {
            _SD_NemoDbContext.Entry(employeeEsiDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeEsiDetail;
        }

        public async Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailsId)
        {
            var EmployeeEsiDetailDelete = await _SD_NemoDbContext.EmployeeEsiDetails.FirstOrDefaultAsync(x => x.Id == GuidEmployeeEsiDetailsId);
            var result = _SD_NemoDbContext.EmployeeEsiDetails.Remove(EmployeeEsiDetailDelete);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        // EmployeeCtc
        

        public async Task<EmployeeCtc> CreateEmployeeCtcComman(EmployeeCtc employeeCtc)
        {
            Log.Information("Entering  CreateEmployeeCtcComman in DL:{EmployeeCtc}", employeeCtc);
            var result = await _SD_NemoDbContext.AddAsync(employeeCtc);
            await _SD_NemoDbContext.SaveChangesAsync();
            Log.Information("Exiting CreateEmployeeCtcComman in DL:{EmployeeCtc}", employeeCtc);

            return employeeCtc;
        }

        public async Task<EmployeeCtc> CreateEmployeeCtc(EmployeeCtc employeeCtc)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeCtc);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeCtc;
        }

        public List<EmployeeCtc> EmployeeCtcList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeCtcs.Include(E => E.EmployeeBasicDetail).Include(P => P.PayHeadTemplate).ToList(); 
        }

        public async Task<EmployeeCtc> EmployeeCtcById(Guid GuidEmployeeCtcId)
        {
            var result = await _SD_NemoDbContext.EmployeeCtcs.FindAsync(GuidEmployeeCtcId);

            return result;
        }

        public async Task<EmployeeCtc> EmployeeCtcUpdateComman(EmployeeCtc employeeCtc)
        {
            _SD_NemoDbContext.Entry(employeeCtc).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeCtc;
        }

        public async Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeCtcId)
        {
            var EmployeeCtcDelete = await _SD_NemoDbContext.EmployeeCtcs.FirstOrDefaultAsync(x => x.EmployeeCtcId == GuidEmployeeCtcId);
            var result = _SD_NemoDbContext.EmployeeCtcs.Remove(EmployeeCtcDelete);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // EmployeeCtcDetail
        
        public async Task<List<EmployeeCtcDetail>> CreateEmployeeCtcComman(List<EmployeeCtcDetail> employeeCtcDetails)
        {
            foreach (var Data in employeeCtcDetails)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return employeeCtcDetails;
        }

        public async Task<EmployeeCtcDetail> CreateEmployeeCtcDetail(EmployeeCtcDetail employeeCtcDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeCtcDetail);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeCtcDetail;
        }

        //public List<EmployeeCtc> EmployeeCtcCommanList()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.EmployeeCtcs.Include(P => P.EmployeeBasicDetail)
        //        .Include(E => E.PayHeadTemplate)
        //        .Include(D => D.EmployeeCtcDetails).ThenInclude(H =>H.PayHead).ThenInclude(G => G.PayHeadGroup)
        //       .ToList();
        //}


        public async Task<List<EmployeeCtc>> EmployeeCtcCommanList()
        {
            return await _SD_NemoDbContext.EmployeeCtcs
                .AsNoTracking()
                .Select(ctc => new EmployeeCtc
                {
                    EmployeeCtcId = ctc.EmployeeCtcId, // From EmployeeCtc table
                    CtcAmount = ctc.CtcAmount, // Example column
                    EffectiveDate = ctc.EffectiveDate, // Example column
                    Status = ctc.Status,

                    // From EmployeeBasicDetail
                    EmployeeBasicDetail = new EmployeeBasicDetail
                    {
                        EmployeeId = ctc.EmployeeBasicDetail.EmployeeId,
                        EmployeeFirstName = ctc.EmployeeBasicDetail.EmployeeFirstName,
                        EmployeeMiddleName = ctc.EmployeeBasicDetail.EmployeeMiddleName,
                        EmployeeLastName = ctc.EmployeeBasicDetail.EmployeeLastName,
                        EmployeeCode = ctc.EmployeeBasicDetail.EmployeeCode, // Example column
                        Status = ctc.EmployeeBasicDetail.Status,
                    },

                    // From PayHeadTemplate
                    PayHeadTemplate = new PayHeadTemplate
                    {
                        PayHeadTemplateId = ctc.PayHeadTemplate.PayHeadTemplateId,
                        SerialNumber = ctc.PayHeadTemplate.SerialNumber,
                        PayHeadTemplateName = ctc.PayHeadTemplate.PayHeadTemplateName,
                        Status = ctc.PayHeadTemplate.Status,
                    },

                    // From EmployeeCtcDetails -> PayHead -> PayHeadGroup
                    EmployeeCtcDetails = ctc.EmployeeCtcDetails.Select(detail => new EmployeeCtcDetail
                    {
                        EmployeeCtcDetailId = detail.EmployeeCtcDetailId,
                        EmployeeCtcId = detail.EmployeeCtcId,
                        Value = detail.Value, // Example column
                        Status = detail.Status,
                        PayHead = new PayHead
                        {
                            PayHeadId = detail.PayHead.PayHeadId,
                            SerialNumber = detail.PayHead.SerialNumber,
                            PayHeadName = detail.PayHead.PayHeadName,
                            PayHeadDisplayName = detail.PayHead.PayHeadDisplayName,
                            PayHeadFrequency = detail.PayHead.PayHeadFrequency,
                            PayHeadType = detail.PayHead.PayHeadType,
                            EligibilityMaxSalaryLimit = detail.PayHead.EligibilityMaxSalaryLimit,
                            EligibilityMinSalaryLimit = detail.PayHead.EligibilityMinSalaryLimit,
                            MinSalaryAmt = detail.PayHead.MinSalaryAmt,
                            MaxSalaryAmt = detail.PayHead.MaxSalaryAmt,
                            PayHeadMaxAmount = detail.PayHead.PayHeadMaxAmount,
                            IsIncludeInCTC = detail.PayHead.IsIncludeInCTC,
                            IsOverrideAtCompanyLevel = detail.PayHead.IsOverrideAtCompanyLevel,
                            PayHeadMaxSalaryAmountAsPerCompany = detail.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                            IsOverrideAtEmployeeLevel = detail.PayHead.IsOverrideAtEmployeeLevel,
                            PayHeadMaxSalaryAmountEmployee = detail.PayHead.PayHeadMaxSalaryAmountEmployee,
                            Status = detail.PayHead.Status,

                            PayHeadGroup = new PayHeadGroup
                            {
                                PayHeadGroupId = detail.PayHead.PayHeadGroup.PayHeadGroupId,
                                SerialNumber = detail.PayHead.PayHeadGroup.SerialNumber,
                                PayHeadGroupName = detail.PayHead.PayHeadGroup.PayHeadGroupName,
                                RoundedOff = detail.PayHead.PayHeadGroup.RoundedOff,
                                EffectiveDate = detail.PayHead.PayHeadGroup.EffectiveDate,
                                Status = detail.PayHead.PayHeadGroup.Status,
                            }
                        }
                    }).ToList()
                })
                .ToListAsync();
        }





        //public async Task<EmployeeCtc> EmployeeCtcCommanById(Guid EmployeeCtcById)
        //{

        //    var result = await _SD_NemoDbContext.EmployeeCtcs.Include(P => P.EmployeeBasicDetail)
        //        .Include(D => D.EmployeeCtcDetails).ThenInclude(H => H.PayHead).ThenInclude(G => G.PayHeadGroup)
        //        .Include(E => E.PayHeadTemplate)
        //        .FirstOrDefaultAsync(x => x.EmployeeCtcId == EmployeeCtcById);



        //    return result;
        //}



        public async Task<EmployeeCtc> EmployeeCtcCommanById(Guid employeeCtcById)
        {
            var result = await _SD_NemoDbContext.EmployeeCtcs
                .AsNoTracking()
                .Where(x => x.EmployeeCtcId == employeeCtcById)
                .Select(ctc => new EmployeeCtc
                {
                    EmployeeCtcId = ctc.EmployeeCtcId, // From EmployeeCtc table
                    CtcAmount = ctc.CtcAmount, // Example column
                    EffectiveDate = ctc.EffectiveDate, // Example column
                    Status = ctc.Status,

                    // From EmployeeBasicDetail
                    EmployeeBasicDetail = new EmployeeBasicDetail
                    {
                        EmployeeId = ctc.EmployeeBasicDetail.EmployeeId,
                        EmployeeFirstName = ctc.EmployeeBasicDetail.EmployeeFirstName,
                        EmployeeMiddleName = ctc.EmployeeBasicDetail.EmployeeMiddleName,
                        EmployeeLastName = ctc.EmployeeBasicDetail.EmployeeLastName,
                        EmployeeCode = ctc.EmployeeBasicDetail.EmployeeCode, // Example column
                        Status = ctc.EmployeeBasicDetail.Status,
                    },

                    // From PayHeadTemplate
                    PayHeadTemplate = new PayHeadTemplate
                    {
                        PayHeadTemplateId = ctc.PayHeadTemplate.PayHeadTemplateId,
                        SerialNumber = ctc.PayHeadTemplate.SerialNumber,
                        PayHeadTemplateName = ctc.PayHeadTemplate.PayHeadTemplateName,
                        Status = ctc.PayHeadTemplate.Status,    
                    },

                    // From EmployeeCtcDetails -> PayHead -> PayHeadGroup
                    EmployeeCtcDetails = ctc.EmployeeCtcDetails.Select(detail => new EmployeeCtcDetail
                    {
                        EmployeeCtcDetailId = detail.EmployeeCtcDetailId,
                        EmployeeCtcId = detail.EmployeeCtcId,
                        Value = detail.Value, // Example column
                        Status = detail.Status,
                        PayHead = new PayHead
                        {
                            PayHeadId = detail.PayHead.PayHeadId,
                            SerialNumber = detail.PayHead.SerialNumber,
                            PayHeadName = detail.PayHead.PayHeadName,
                            PayHeadDisplayName = detail.PayHead.PayHeadDisplayName,
                            PayHeadFrequency = detail.PayHead.PayHeadFrequency,
                            PayHeadType = detail.PayHead.PayHeadType,
                            EligibilityMaxSalaryLimit = detail.PayHead.EligibilityMaxSalaryLimit,
                            EligibilityMinSalaryLimit = detail.PayHead.EligibilityMinSalaryLimit,
                            MinSalaryAmt = detail.PayHead.MinSalaryAmt,
                            MaxSalaryAmt = detail.PayHead.MaxSalaryAmt,
                            PayHeadMaxAmount = detail.PayHead.PayHeadMaxAmount,
                            IsIncludeInCTC = detail.PayHead.IsIncludeInCTC,
                            IsOverrideAtCompanyLevel = detail.PayHead.IsOverrideAtCompanyLevel,
                            PayHeadMaxSalaryAmountAsPerCompany = detail.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
                            IsOverrideAtEmployeeLevel = detail.PayHead.IsOverrideAtEmployeeLevel,
                            PayHeadMaxSalaryAmountEmployee = detail.PayHead.PayHeadMaxSalaryAmountEmployee,
                            Status = detail.PayHead.Status,

                            PayHeadGroup = new PayHeadGroup
                            {
                                PayHeadGroupId = detail.PayHead.PayHeadGroup.PayHeadGroupId,
                                SerialNumber = detail.PayHead.PayHeadGroup.SerialNumber,
                                PayHeadGroupName = detail.PayHead.PayHeadGroup.PayHeadGroupName,
                                RoundedOff = detail.PayHead.PayHeadGroup.RoundedOff,
                                EffectiveDate = detail.PayHead.PayHeadGroup.EffectiveDate,
                                Status = detail.PayHead.PayHeadGroup.Status,



                            }
                        }
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return result;
        }





        public async Task<List<EmployeeCtcDetail>> EmployeeCtcUpdateComman(List<EmployeeCtcDetail> employeeCtcDetails)
        {
            foreach (var Data in employeeCtcDetails)
            {

                _SD_NemoDbContext.Entry(Data).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();
            }
            return employeeCtcDetails;


        }



        public async Task<bool> DeleteEmployeeCtcDetail(Guid GuidEmployeeId)
        {
            var EmployeeCtcDelete = await _SD_NemoDbContext.EmployeeCtcDetails.FirstOrDefaultAsync(x => x.EmployeeCtcId == GuidEmployeeId);
            var result = _SD_NemoDbContext.EmployeeCtcDetails.Remove(EmployeeCtcDelete);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // Employee Allowed Leaves

        public async Task<EmployeeAllowedLeaves> CreateEmployeeAllowedLeaves(EmployeeAllowedLeaves employeeAllowedLeaves)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeAllowedLeaves);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeAllowedLeaves;
        }

        public List<EmployeeAllowedLeaves> EmployeeAllowedLeavesList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeAllowedLeaves.ToList();
        }

        public async Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesById(Guid employeeAllowedLeavesId)
        {
            var result = await _SD_NemoDbContext.EmployeeAllowedLeaves.FindAsync(employeeAllowedLeavesId);

            return result;
        }

        public async Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesUpdate(EmployeeAllowedLeaves employeeAllowedLeaves)
        {
            _SD_NemoDbContext.Entry(employeeAllowedLeaves).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeAllowedLeaves;
        }

        public async Task<bool> DeleteEmployeeAllowedLeaves(Guid employeeAllowedLeavesId)
        {
            var EmployeeAllowedLeaves = await _SD_NemoDbContext.EmployeeAllowedLeaves.FirstOrDefaultAsync(x => x.Id == employeeAllowedLeavesId);
            var result = _SD_NemoDbContext.EmployeeAllowedLeaves.Remove(EmployeeAllowedLeaves);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // Employee Leaves Taken


        public async Task<EmployeeLeavesTaken> CreateEmployeeLeavesTaken(EmployeeLeavesTaken employeeLeavesTaken)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeLeavesTaken);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeLeavesTaken;
        }

        public List<EmployeeLeavesTaken> EmployeeLeavesTakenList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeLeavesTakens.ToList();
        }

        public async Task<EmployeeLeavesTaken> EmployeeLeavesTakenById(Guid employeeLeavesTakenId)
        {
            var result = await _SD_NemoDbContext.EmployeeLeavesTakens.FindAsync(employeeLeavesTakenId);

            return result;
        }

        public async Task<EmployeeLeavesTaken> EmployeeLeavesTakenUpdate(EmployeeLeavesTaken employeeLeavesTaken)
        {
            _SD_NemoDbContext.Entry(employeeLeavesTaken).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeLeavesTaken;
        }

        public async Task<bool> DeleteEmployeeLeavesTaken(Guid employeeLeavesTakenId)
        {
            var EmployeeLeavesTaken = await _SD_NemoDbContext.EmployeeLeavesTakens.FirstOrDefaultAsync(x => x.Id == employeeLeavesTakenId);
            var result = _SD_NemoDbContext.EmployeeLeavesTakens.Remove(EmployeeLeavesTaken);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //=================================TDS===================================

        public async Task<List<EmployeeCtc>> GetEmployeesWithTDSAsync()
        {
            var result = await _SD_NemoDbContext.EmployeeCtcs
                .Where(e => e.EmployeeCtcDetails.Any(d => d.PayHead.PayHeadName.Contains("TDS")))
                .Select(e => new EmployeeCtc
                {
                    EmployeeCtcId = e.EmployeeCtcId,
                    EmployeeId = e.EmployeeId,
                    SerialNumber = e.SerialNumber,
                    EffectiveDate = e.EffectiveDate,
                    CtcAmount = e.CtcAmount,
                    EmployeeCtcDetails = e.EmployeeCtcDetails
                        .Where(d => d.PayHead.PayHeadName.Contains("TDS"))
                        .Select(d => new EmployeeCtcDetail
                        {
                            EmployeeCtcDetailId = d.EmployeeCtcDetailId,
                            PayHeadId = d.PayHeadId,
                            PayHead = new PayHead
                            {
                                PayHeadId = d.PayHead.PayHeadId,
                                PayHeadName = d.PayHead.PayHeadName
                            },
                            Value = d.Value
                        }).ToList()
                })
                .ToListAsync();
            return result;
        }
    }
}
