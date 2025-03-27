using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Asn1.Ocsp;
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

        private readonly ITenantDbContextFactory _dbContextFactory;
        private readonly ILogger<PayRoll_DL> _logger;
        public PayRoll_DL(ITenantDbContextFactory dbContextFactory, ILogger<PayRoll_DL> logger)
        {
            _dbContextFactory = dbContextFactory;
            _logger = logger;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<PayHead> CreatePayHead(PayHead payHead)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("Entering CreatePayHead  in DAl from the database.{PayHead}", payHead);
            var result = await _SD_NemoDbContext.AddAsync(payHead);
            _SD_NemoDbContext.SaveChanges();
            _logger.LogInformation("Existing CreatePayHead  in DAl from the database.{result}", result);

            return payHead;
        }

        public List<PayHead> PayHeadList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("PayHeadList in DAl start here..");
            var result = _SD_NemoDbContext;

            _logger.LogInformation("PayHeadList in DAl end here with Response{result}..", result);
            return result.PayHeads.ToList();
        }

        public async Task<PayHead> PayHeadById(Guid guidPayHeadId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("PayHeadById in DAl start here..{guidPayHeadId}", guidPayHeadId);

            var PayHeaddto = await _SD_NemoDbContext.PayHeads.FindAsync(guidPayHeadId);

            _logger.LogInformation("PayHeadById in DAl end here with Response{PayHeaddto}..", PayHeaddto);

            return PayHeaddto;

        }
        public async Task<PayHead> PayHeadUpdate(PayHead payHead)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("PayHeadUpdate in DAl start here. with Request.{payHead}", payHead);

            _SD_NemoDbContext.Entry(payHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("PayHeadUpdate in DAl end here with Response{PayHeaddto}..", payHead);

            return payHead;
        }

        public async Task<bool> DeletePayHead(Guid guidPayHeadId)
        {
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("CreatePayHeadDetail in DAl start here. with Request.{payHeadDetail}", payHeadDetail);

            var result = await _SD_NemoDbContext.AddAsync(payHeadDetail);
            _SD_NemoDbContext.SaveChanges();

            _logger.LogInformation("CreatePayHeadDetail in DAl start here. with Response.{payHeadDetail}", payHeadDetail);

            return payHeadDetail;
        }

        public List<PayHeadDetail> PayHeadDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("PayHeadDetailList in DAl start here");
            var result = _SD_NemoDbContext;

            _logger.LogInformation("PayHeadDetailList in DAl end here with Response{result}", result);

            return result.PayHeadDetails.Include(P => P.PayHead).ToList();
        }

        public async Task<PayHeadDetail> PayHeadDetailById(Guid guidPayHeadDetailId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("PayHeadDetailById in DAl start here ...");
            var PayHeadDetail = await _SD_NemoDbContext.PayHeadDetails.FindAsync(guidPayHeadDetailId);
            _logger.LogInformation("PayHeadDetailById in DAl end here.. ");

            return PayHeadDetail;

        }
        public async Task<PayHeadDetail> PayHeadDetailUpdate(PayHeadDetail payHeadDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("PayHeadDetailUpdate in DAl start here ...");

            _SD_NemoDbContext.Entry(payHeadDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("PayHeadDetailUpdate in DAl end here ...");

            return payHeadDetail;
        }

        public async Task<bool> DeletePayHeadDetail(Guid guidPayHeadDetailId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("DeletePayHeadDetail in DAl start here ...");

            var payHeadDetailToDelet = await _SD_NemoDbContext.PayHeads.FirstOrDefaultAsync(x => x.PayHeadId == guidPayHeadDetailId);
            var result = _SD_NemoDbContext.PayHeads.Remove(payHeadDetailToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DeletePayHeadDetail in DAl end here ...");

            return true;
        }

        //payheadcommanlist..............x........................x.......................x..................................x.............................x

        public async Task<List<PayHead>> PayHeadCommanList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            _logger.LogInformation("PayHeadCommanList in DAL start here ...");

            // Retrieve and group PayHead data by PayHeadGroupName asynchronously
            var result = await _SD_NemoDbContext.PayHeads
                .AsNoTracking()
                .Include(ph => ph.PayHeadGroup)
                .Include(ph => ph.PayHeadDetails)
                    .ThenInclude(s => s.PayHeadSlabs)
                    .ThenInclude(m => m.PayHeadSlabMappings)
                    .ThenInclude(h => h.PayHead)
                .Include(ph => ph.PayHeadDetails)
                    .ThenInclude(pd => pd.PayHeadCalculations)
                    .ThenInclude(a => a.PayHead)
                    .ThenInclude(h => h.PayHeadGroup)
                .ToListAsync(); // Use ToListAsync for asynchronous data retrieval

            // Grouping the data by PayHeadGroupName asynchronously
            var groupedData = result
                .GroupBy(ph => new { ph.PayHeadGroup.PayHeadGroupName, ph.SerialNumber, ph.PayHeadName })
                .SelectMany(group => group) // Flatten the grouped data back into a list of PayHead entities
                .ToList();

            _logger.LogInformation("PayHeadCommanList in DAL end here ...");

            return groupedData;
        }

        /// Payheadtemplate................x................................x.......................x

        public async Task<PayHeadTemplate> CreatePayHeadTemplateCommon(PayHeadTemplate payHeadTemplate)
        {
            using var _SD_NemoDbContext = GetDbContext();
            Log.Information("Entering CreatePayHeadTemplateCommon in DatabaseLayer:{PayHeadTemplate}", payHeadTemplate);
            var result = await _SD_NemoDbContext.AddAsync(payHeadTemplate);
            _SD_NemoDbContext.SaveChanges();
            Log.Information("exiting CreatePayHeadTemplateCommon in DatabaseLayer:{PayHeadTemplate}", payHeadTemplate );
            return payHeadTemplate;
        }

        public async Task<List<PayHeadTemplate>> GetPayHeadTemplateIdsAndNames()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.PayHeadTemplates
                         .Select(t => new PayHeadTemplate { PayHeadTemplateId = t.PayHeadTemplateId, PayHeadTemplateName = t.PayHeadTemplateName , Status = t.Status })
                         .ToListAsync();
            return result;
        }

        public async Task<PayHeadTemplate> PayHeadTemplateCommanById(Guid PayHeadTemplateId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.PayHeadTemplates
                .AsNoTracking()
               .Include(T => T.PayHeadTemplateMappings).ThenInclude(Pm => Pm.PayHead).ThenInclude(D => D.PayHeadGroup)
               .Include(T => T.PayHeadTemplateMappings).ThenInclude(Pm => Pm.PayHead).ThenInclude(Pd => Pd.PayHeadDetails)
               .ThenInclude(S => S.PayHeadSlabs).ThenInclude(M => M.PayHeadSlabMappings).ThenInclude(H => H.PayHead)
               .Include(T => T.PayHeadTemplateMappings)
               .ThenInclude(H => H.PayHeadTemplateDetails).ThenInclude(P => P.PayHead).ThenInclude(C => C.PayHeadGroup)
                .FirstOrDefaultAsync(x => x.PayHeadTemplateId == PayHeadTemplateId);
            return result;
        }

        public async Task<List<PayHeadTemplate>> PayHeadTemplateListCommon()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.PayHeadTemplates
                .AsNoTracking()
                .Select(t => new PayHeadTemplate
                {
                    PayHeadTemplateId = t.PayHeadTemplateId,
                    SerialNumber = t.SerialNumber,
                    PayHeadTemplateName = t.PayHeadTemplateName,
                    PayHeadTemplateDescription = t.PayHeadTemplateDescription,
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
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.PayHeadTemplates.Where(X => X.PayHeadTemplateId == PayheadtemplateId).ToList();
            //  .Include(M => M.PayHeadTemplateMappings)
            //  .ThenInclude(D => D.PayHeadTemplateDetails).ThenInclude(P => P.PayHead).ToList();


        }

        public async Task<PayHeadTemplate> PayHeadTemplateById(Guid guidPayHeadTemplateId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var PayHeadTemplatedto = await _SD_NemoDbContext.PayHeadTemplates.FindAsync(guidPayHeadTemplateId);

            return PayHeadTemplatedto;

        }
        public async Task<PayHeadTemplate> PayHeadTemplateUpdate(PayHeadTemplate payHeadTemplate)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(payHeadTemplate).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadTemplate;
        }

        public async Task<bool> DeletePayHeadTemplate(Guid guidPayHeadTemplateId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var payheadTemplateToDelet = await _SD_NemoDbContext.PayHeadTemplates.FirstOrDefaultAsync(x => x.PayHeadTemplateId == guidPayHeadTemplateId);
            var result = _SD_NemoDbContext.PayHeadTemplates.Remove(payheadTemplateToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
        //PayHeadTemplateMappingCommon..................x............................x......................x........................x

        public async Task<List<PayHeadTemplateMapping>> CreatePayHeadTemplateCommon(List<PayHeadTemplateMapping> payHeadTemplateMappings)
        {
            using var _SD_NemoDbContext = GetDbContext();
            foreach (var Data in payHeadTemplateMappings)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return payHeadTemplateMappings;
        }

        public async Task<PayHeadTemplateMapping> CreatePayHeadTemplateonUpdate(PayHeadTemplateMapping payHeadTemplateMappings)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadTemplateMappings);
            _SD_NemoDbContext.SaveChanges();
            return payHeadTemplateMappings;
        }


        public async Task<PayHeadTemplateMapping> PayHeadTemplateUpdate(PayHeadTemplateMapping payHeadTemplateMappings)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(payHeadTemplateMappings).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadTemplateMappings;


        }

        public List<PayHeadTemplateMapping> PayHeadTemplateMappingList(Guid PayheadtemplateId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.PayHeadTemplateMappings.Where(X => X.PayHeadTemplateId == PayheadtemplateId).ToList();
            //  .Include(D => D.PayHeadTemplateDetails).ThenInclude(P => P.PayHead).ToList();


        }

        public async Task<bool> DeletePayHeadTemplateMapping(Guid guidPayHeadTemplateMappingId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var payheadTemplateMappingToDelet = await _SD_NemoDbContext.PayHeadTemplateMappings.FirstOrDefaultAsync(x => x.PayHeadTemplateMappingId == guidPayHeadTemplateMappingId);
            
            var result = _SD_NemoDbContext.PayHeadTemplateMappings.Remove(payheadTemplateMappingToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        /////PayHeadTemplateDetailCommon..................x............................x......................x........................x

        public async Task<List<PayHeadTemplateDetail>> CreatePayHeadTemplateCommon(List<PayHeadTemplateDetail> payHeadTemplateDetailList)
        {
            using var _SD_NemoDbContext = GetDbContext();
            foreach (var Data in payHeadTemplateDetailList )
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }
         
            return payHeadTemplateDetailList;
        }

        public async Task<PayHeadTemplateDetail> CreatePayHeadTemplateonUpdate(PayHeadTemplateDetail payHeadTemplateDetailList)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadTemplateDetailList);
            _SD_NemoDbContext.SaveChanges();
            return payHeadTemplateDetailList;
        }

        public List<PayHeadTemplateDetail> PayHeadTemplateDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
            var PayHeadTemplateDetaildto = await _SD_NemoDbContext.PayHeadTemplateDetails.Include(H => H.PayHead).Include(C => C.CustomFormula).Include(Pm =>Pm.PayHeadTemplateMapping).ThenInclude(Ph => Ph.PayHead).FirstOrDefaultAsync(X => X.PayHeadTemplateDetailsId == guidPayHeadTemplateDetailId);

            return PayHeadTemplateDetaildto;

        }

        public async Task<PayHeadTemplateDetail> PayHeadTemplateUpdate(PayHeadTemplateDetail payHeadTemplateDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(payHeadTemplateDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadTemplateDetail;


        }
        //PayheadGroupComman....................x.........................................x.....................................x................x

        public  async Task<List<PayHeadGroup>> PayHeadGroupCommanList()
        {
            using var _SD_NemoDbContext = GetDbContext();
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

        public async Task<PayHeadGroup> PayHeadGroupCommanListByID(Guid guidpayHeadGroupBylId)
        {
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadGroupMapping);
            _SD_NemoDbContext.SaveChanges();
            return payHeadGroupMapping;
        }

        public List<PayHeadGroupMapping> PayHeadGroupMappingList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.PayHeadGroupMappings.Include(C => C.PayHeadGroup).Include(Cb => Cb.companyBranch).ToList(); 
        }

        public async Task<PayHeadGroupMapping> payHeadGroupMappingDtoById(Guid guidpayHeadGroupMappingBylId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var payHeadGroupMapping = await _SD_NemoDbContext.PayHeadGroupMappings.Include(C => C.companyBranch).Include(P => P.PayHeadGroup).FirstOrDefaultAsync(x => x.PayHeadGroupMappingId == guidpayHeadGroupMappingBylId);

            return payHeadGroupMapping;

        }
        public async Task<PayHeadGroupMapping> PayHeadGroupMappingDtoUpdate(PayHeadGroupMapping payHeadGroupMapping)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(payHeadGroupMapping).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadGroupMapping;
        }

        public async Task<PayHeadGroupMapping> PayHeadGroupUpdate(PayHeadGroupMapping payHeadGroupMapping)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(payHeadGroupMapping).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadGroupMapping;
        }

        public async Task<bool> DeletepayHeadGroupMapping(Guid guidpayHeadGroupMappingBylId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var payHeadGroupMappingToDelet = await _SD_NemoDbContext.PayHeadGroupMappings.FirstOrDefaultAsync(x => x.PayHeadGroupMappingId == guidpayHeadGroupMappingBylId);
            var result = _SD_NemoDbContext.PayHeadGroupMappings.Remove(payHeadGroupMappingToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        /////EmployeeMonthlyPay...................x............................x......................x........................x

        public async Task<EmployeeMonthlyPay> CreateEmployeeMonthlyPay(EmployeeMonthlyPay employeeMonthlyPay)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeMonthlyPay);
            _SD_NemoDbContext.SaveChanges();
            return employeeMonthlyPay;
        }

        public List<EmployeeMonthlyPay> EmployeeMonthlyPayList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeMonthlyPays.ToList();
        }

        public async Task<EmployeeMonthlyPay> EmployeeMonthlyPayById(Guid guidEmployeeMonthlyPayId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeMonthlyPay = await _SD_NemoDbContext.EmployeeMonthlyPays.FindAsync(guidEmployeeMonthlyPayId);

            return EmployeeMonthlyPay;

        }
        public async Task<EmployeeMonthlyPay> EmployeeMonthlyPayUpdate(EmployeeMonthlyPay employeeMonthlyPay)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeMonthlyPay).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeMonthlyPay;
        }

        public async Task<bool> DeleteEmployeeMonthlyPay(Guid guidEmployeeMonthlyPayId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeMonthlyPayToDelet = await _SD_NemoDbContext.EmployeeMonthlyPays.FirstOrDefaultAsync(x => x.Id == guidEmployeeMonthlyPayId);
            var result = _SD_NemoDbContext.EmployeeMonthlyPays.Remove(EmployeeMonthlyPayToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        /////PayHeadGroup...................x............................x......................x........................x

        public async Task<PayHeadGroup> CreatePayHeadGroup(PayHeadGroup payHeadGroup)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadGroup);
            _SD_NemoDbContext.SaveChanges();
            return payHeadGroup;
        }

        public List<PayHeadGroup> PayHeadGroupList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.PayHeadGroups.ToList();
        }

        public async Task<PayHeadGroup> PayHeadGroupById(Guid guidPayHeadGroupById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var payheadDeduction = await _SD_NemoDbContext.PayHeadGroups.FindAsync(guidPayHeadGroupById);

            return payheadDeduction;

        }
        public async Task<PayHeadGroup> PayHeadGroupUpdate(PayHeadGroup payHeadGroup)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(payHeadGroup).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadGroup;
        }

        public async Task<bool> DeletePayHeadGroup(Guid guidPayHeadGroupById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var payHeadGroupToDelet = await _SD_NemoDbContext.PayHeadGroups.FirstOrDefaultAsync(x => x.PayHeadGroupId == guidPayHeadGroupById);
            var result = _SD_NemoDbContext.PayHeadGroups.Remove(payHeadGroupToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // EmployeeEsiDetails...............x..........................x.....................x..........................x........................x........................x...............x

        public async Task<EmployeeEsiDetail> CreateEmployeeEsiDetail(EmployeeEsiDetail employeeEsiDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeEsiDetail);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeEsiDetail;
        }

        public List<EmployeeEsiDetail> EmployeeEsiDetailsList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeEsiDetails.ToList();
        }

        public List<EmployeeEsiDetail> EmployeeEsiDetailsById(Guid EmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeEsiDetail = _SD_NemoDbContext.EmployeeEsiDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeeEsiDetail;
        }

        public async Task<EmployeeEsiDetail> EmployeeEsiDetailUpdate(EmployeeEsiDetail employeeEsiDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeEsiDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeEsiDetail;
        }

        public async Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailsId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeEsiDetailDelete = await _SD_NemoDbContext.EmployeeEsiDetails.FirstOrDefaultAsync(x => x.Id == GuidEmployeeEsiDetailsId);
            var result = _SD_NemoDbContext.EmployeeEsiDetails.Remove(EmployeeEsiDetailDelete);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // EmployeeCtc........................x.......................x.................................x................................x............................x
        
        public async Task<EmployeeCtc> CreateEmployeeCtcComman(EmployeeCtc employeeCtc)
        {
            using var _SD_NemoDbContext = GetDbContext();
            Log.Information("Entering  CreateEmployeeCtcComman in DL:{EmployeeCtc}", employeeCtc);
            var result = await _SD_NemoDbContext.AddAsync(employeeCtc);
            await _SD_NemoDbContext.SaveChangesAsync();
            Log.Information("Exiting CreateEmployeeCtcComman in DL:{EmployeeCtc}", employeeCtc);
            return employeeCtc;
        }

        public async Task<List<EmployeeCtc>> CreateMultipleEmployeeCtc(List<EmployeeCtc> employeeCtcs)
        {
            using var _SD_NemoDbContext = GetDbContext();
            Log.Information("Entering CreateMultipleEmployeeCtc in DL with data: {@EmployeeCtcs}", employeeCtcs);
            await _SD_NemoDbContext.AddRangeAsync(employeeCtcs); 
            await _SD_NemoDbContext.SaveChangesAsync();
            Log.Information("Exiting CreateMultipleEmployeeCtc in DL with data: {@EmployeeCtcs}", employeeCtcs);
            return employeeCtcs;
        }

        public async Task<List<EmployeeCtcDetail>> CreateEmployeeCtcDetailComman(List<EmployeeCtcDetail> employeeCtcDetails)
        {
            using var _SD_NemoDbContext = GetDbContext();
            foreach (var Data in employeeCtcDetails)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return employeeCtcDetails;
        }

        public async Task<EmployeeCtc> EmployeeCtcUpdateComman(EmployeeCtc employeeCtc)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeCtc).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeCtc;
        }
        public async Task<List<EmployeeCtcDetail>> EmployeeCtcDetailUpdateComman(List<EmployeeCtcDetail> employeeCtcDetails)
        {
            using var _SD_NemoDbContext = GetDbContext();
            foreach (var Data in employeeCtcDetails)
            {

                _SD_NemoDbContext.Entry(Data).State = EntityState.Modified;
                await _SD_NemoDbContext.SaveChangesAsync();
            }
            return employeeCtcDetails;


        }

        // EmployeeCtcDetail
        
        public async Task<List<EmployeeCtc>> EmployeeCtcCommanList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            return await _SD_NemoDbContext.EmployeeCtcs
                .AsNoTracking()
                .Select(ctc => new EmployeeCtc
                {
                    EmployeeCtcId = ctc.EmployeeCtcId, // From EmployeeCtc table
                    CtcAmount = ctc.CtcAmount, 
                    MonthlyCtcAmount = ctc.MonthlyCtcAmount,// Example column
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

        public async Task<EmployeeCtc> EmployeeCtcCommanById(Guid EmployeeCtcById)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.EmployeeCtcs.Include(P => P.EmployeeBasicDetail)
                .Include(D => D.EmployeeCtcDetails).ThenInclude(H => H.PayHead).ThenInclude(G => G.PayHeadGroup)
                .Include(E => E.PayHeadTemplate)
                .FirstOrDefaultAsync(x => x.EmployeeCtcId == EmployeeCtcById);

            return result;
        }



        //public async Task<EmployeeCtc> EmployeeCtcCommanById(Guid employeeCtcById)
        //{
        //    var result = await _SD_NemoDbContext.EmployeeCtcs
        //        .AsNoTracking()
        //        .Where(x => x.EmployeeCtcId == employeeCtcById)
        //        .Select(ctc => new EmployeeCtc
        //        {
        //            EmployeeCtcId = ctc.EmployeeCtcId, // From EmployeeCtc table
        //            CtcAmount = ctc.CtcAmount, // Example column
        //            EffectiveDate = ctc.EffectiveDate, // Example column
        //            Status = ctc.Status,

        //            // From EmployeeBasicDetail
        //            EmployeeBasicDetail = new EmployeeBasicDetail
        //            {
        //                EmployeeId = ctc.EmployeeBasicDetail.EmployeeId,
        //                EmployeeFirstName = ctc.EmployeeBasicDetail.EmployeeFirstName,
        //                EmployeeMiddleName = ctc.EmployeeBasicDetail.EmployeeMiddleName,
        //                EmployeeLastName = ctc.EmployeeBasicDetail.EmployeeLastName,
        //                EmployeeCode = ctc.EmployeeBasicDetail.EmployeeCode, // Example column
        //                Status = ctc.EmployeeBasicDetail.Status,
        //            },

        //            // From PayHeadTemplate
        //            PayHeadTemplate = new PayHeadTemplate
        //            {
        //                PayHeadTemplateId = ctc.PayHeadTemplate.PayHeadTemplateId,
        //                SerialNumber = ctc.PayHeadTemplate.SerialNumber,
        //                PayHeadTemplateName = ctc.PayHeadTemplate.PayHeadTemplateName,
        //                Status = ctc.PayHeadTemplate.Status,    
        //            },

        //            // From EmployeeCtcDetails -> PayHead -> PayHeadGroup
        //            EmployeeCtcDetails = ctc.EmployeeCtcDetails.Select(detail => new EmployeeCtcDetail
        //            {
        //                EmployeeCtcDetailId = detail.EmployeeCtcDetailId,
        //                EmployeeCtcId = detail.EmployeeCtcId,
        //                Value = detail.Value, // Example column
        //                Status = detail.Status,
        //                PayHead = new PayHead
        //                {
        //                    PayHeadId = detail.PayHead.PayHeadId,
        //                    SerialNumber = detail.PayHead.SerialNumber,
        //                    PayHeadName = detail.PayHead.PayHeadName,
        //                    PayHeadDisplayName = detail.PayHead.PayHeadDisplayName,
        //                    PayHeadFrequency = detail.PayHead.PayHeadFrequency,
        //                    PayHeadType = detail.PayHead.PayHeadType,
        //                    EligibilityMaxSalaryLimit = detail.PayHead.EligibilityMaxSalaryLimit,
        //                    EligibilityMinSalaryLimit = detail.PayHead.EligibilityMinSalaryLimit,
        //                    MinSalaryAmt = detail.PayHead.MinSalaryAmt,
        //                    MaxSalaryAmt = detail.PayHead.MaxSalaryAmt,
        //                    PayHeadMaxAmount = detail.PayHead.PayHeadMaxAmount,
        //                    IsIncludeInCTC = detail.PayHead.IsIncludeInCTC,
        //                    IsOverrideAtCompanyLevel = detail.PayHead.IsOverrideAtCompanyLevel,
        //                    PayHeadMaxSalaryAmountAsPerCompany = detail.PayHead.PayHeadMaxSalaryAmountAsPerCompany,
        //                    IsOverrideAtEmployeeLevel = detail.PayHead.IsOverrideAtEmployeeLevel,
        //                    PayHeadMaxSalaryAmountEmployee = detail.PayHead.PayHeadMaxSalaryAmountEmployee,
        //                    Status = detail.PayHead.Status,

        //                    PayHeadGroup = new PayHeadGroup
        //                    {
        //                        PayHeadGroupId = detail.PayHead.PayHeadGroup.PayHeadGroupId,
        //                        SerialNumber = detail.PayHead.PayHeadGroup.SerialNumber,
        //                        PayHeadGroupName = detail.PayHead.PayHeadGroup.PayHeadGroupName,
        //                        RoundedOff = detail.PayHead.PayHeadGroup.RoundedOff,
        //                        EffectiveDate = detail.PayHead.PayHeadGroup.EffectiveDate,
        //                        Status = detail.PayHead.PayHeadGroup.Status,



        //                    }
        //                }
        //            }).ToList()
        //        })
        //        .FirstOrDefaultAsync();

        //    return result;
        //}
        public async Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeCtcId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeCtcDelete = await _SD_NemoDbContext.EmployeeCtcs.FirstOrDefaultAsync(x => x.EmployeeCtcId == GuidEmployeeCtcId);
            var result = _SD_NemoDbContext.EmployeeCtcs.Remove(EmployeeCtcDelete);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // Employee Allowed Leaves..................x................x....................x................x.................x.............................x

        public async Task<EmployeeAllowedLeaves> CreateEmployeeAllowedLeaves(EmployeeAllowedLeaves employeeAllowedLeaves)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeAllowedLeaves);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeAllowedLeaves;
        }

        public List<EmployeeAllowedLeaves> EmployeeAllowedLeavesList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeAllowedLeaves.ToList();
        }

        public async Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesById(Guid employeeAllowedLeavesId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.EmployeeAllowedLeaves.FindAsync(employeeAllowedLeavesId);

            return result;
        }

        public async Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesUpdate(EmployeeAllowedLeaves employeeAllowedLeaves)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeAllowedLeaves).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeAllowedLeaves;
        }

        public async Task<bool> DeleteEmployeeAllowedLeaves(Guid employeeAllowedLeavesId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeAllowedLeaves = await _SD_NemoDbContext.EmployeeAllowedLeaves.FirstOrDefaultAsync(x => x.Id == employeeAllowedLeavesId);
            var result = _SD_NemoDbContext.EmployeeAllowedLeaves.Remove(EmployeeAllowedLeaves);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        // Employee Leaves Taken

        public async Task<EmployeeLeavesTaken> CreateEmployeeLeavesTaken(EmployeeLeavesTaken employeeLeavesTaken)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeLeavesTaken);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeeLeavesTaken;
        }

        public List<EmployeeLeavesTaken> EmployeeLeavesTakenList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeLeavesTakens.ToList();
        }

        public async Task<EmployeeLeavesTaken> EmployeeLeavesTakenById(Guid employeeLeavesTakenId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.EmployeeLeavesTakens.FindAsync(employeeLeavesTakenId);

            return result;
        }

        public async Task<EmployeeLeavesTaken> EmployeeLeavesTakenUpdate(EmployeeLeavesTaken employeeLeavesTaken)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeLeavesTaken).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeLeavesTaken;
        }

        public async Task<bool> DeleteEmployeeLeavesTaken(Guid employeeLeavesTakenId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeLeavesTaken = await _SD_NemoDbContext.EmployeeLeavesTakens.FirstOrDefaultAsync(x => x.Id == employeeLeavesTakenId);
            var result = _SD_NemoDbContext.EmployeeLeavesTakens.Remove(EmployeeLeavesTaken);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //=================================TDS===================================

        public async Task<List<EmployeeCtc>> GetEmployeesWithTDSAsync()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.EmployeeCtcs
                .Where(e => e.EmployeeCtcDetails.Any(d => d.PayHead.PayHeadName.Contains("TDS") && d.Value > 0))
                .Include(e => e.EmployeeBasicDetail) 
                    .ThenInclude(emp => emp.Designation) 
                .Include(e => e.EmployeeBasicDetail) 
                    .ThenInclude(emp => emp.Department) 
                .Include(e => e.EmployeeBasicDetail) 
                    .ThenInclude(emp => emp.EmployeeStatutoryIdentityNo) 
                .Select(e => new EmployeeCtc
                {
                    EmployeeCtcId = e.EmployeeCtcId,
                    EmployeeId = e.EmployeeId,
                    SerialNumber = e.SerialNumber,
                    EffectiveDate = e.EffectiveDate,
                    CtcAmount = e.CtcAmount,
                    EmployeeBasicDetail = new EmployeeBasicDetail
                    {                       
                        EmployeeId = e.EmployeeBasicDetail.EmployeeId,
                        EmployeeCode = e.EmployeeBasicDetail.EmployeeCode,
                        EmployeeFirstName = e.EmployeeBasicDetail.EmployeeFirstName,
                        EmployeeMiddleName = string.IsNullOrWhiteSpace(e.EmployeeBasicDetail.EmployeeMiddleName) ? " " : e.EmployeeBasicDetail.EmployeeMiddleName, 
                        EmployeeLastName = e.EmployeeBasicDetail.EmployeeLastName,
                        Designation = new Designation
                        {
                            DesignationName = e.EmployeeBasicDetail.Designation.DesignationName
                        },
                        Department = new Department
                        {
                            DepartmentName = e.EmployeeBasicDetail.Department.DepartmentName
                        },                
                        EmployeeStatutoryIdentityNo = e.EmployeeBasicDetail.EmployeeStatutoryIdentityNo
                            .Select(st => new EmployeeStatutoryIdentityNo
                            {
                                Id = st.Id,
                                TDSRegime = st.TDSRegime,
                                EmployeePanno = st.EmployeePanno,
                            }).ToList()
                    },
               
                    EmployeeCtcDetails = e.EmployeeCtcDetails
                        .Where(d => d.PayHead.PayHeadName.Contains("TDS") && d.Value > 0)
                        .Select(d => new EmployeeCtcDetail
                        {
                            EmployeeCtcDetailId = d.EmployeeCtcDetailId,
                            PayHeadId = d.PayHeadId,
                            PayHead = new PayHead
                            {
                                PayHeadName = d.PayHead.PayHeadName
                            },
                            Value = d.Value
                        }).ToList()
                })
                .ToListAsync();
            return result;
        }

        public UtilityFinancialYear GetFinancialYearById(Guid financialYearId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result =  _SD_NemoDbContext.UtilityFinancialYears.FirstOrDefault(fy => fy.UtilityFinancialYearId == financialYearId);
            return result;
        }

        public List<(int Year, int Month)> GetYearMonthRange(string startingYearMonth, string endingYearMonth)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var startParts = startingYearMonth.Split('-');
            int startYear = int.Parse(startParts[0]);
            int startMonth = int.Parse(startParts[1]);

            var endParts = endingYearMonth.Split('-');
            int endYear = int.Parse(endParts[0]);
            int endMonth = int.Parse(endParts[1]);

            var yearMonthList = new List<(int Year, int Month)>();

            for (int year = startYear; year <= endYear; year++)
            {
                int monthStart = (year == startYear) ? startMonth : 1;
                int monthEnd = (year == endYear) ? endMonth : 12;

                for (int month = monthStart; month <= monthEnd; month++)
                {
                    yearMonthList.Add((year, month));
                }
            }

            return yearMonthList;
        }

        public async Task<List<FixedSalaryResponseModelDto>> GetEmployeeDetailFixedSalary(Guid employeeId, int year, int month)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var months = new[]
            {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
            };

            string monthName = months[month - 1];
            string yearString = year.ToString();

            var salaries = await _SD_NemoDbContext.Salaries
                .Include(s => s.SalaryDetails)
                    .ThenInclude(sd => sd.EmployeeCtcDetail)
                //.Include(s => s.SalaryDetails)
                    .ThenInclude(sd => sd.PayHead)
                .Where(s => s.EmployeeId == employeeId &&
                            s.Month == monthName &&
                            s.SalaryYear == yearString)
                .Select(s => new
                {
                    Salary = s,
                    TDSValue = s.SalaryDetails
                        .Where(sd => sd.EmployeeCtcDetail.PayHead.PayHeadName == "TDS")
                        .Select(sd => sd.Amount)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return salaries.Select(s => new FixedSalaryResponseModelDto
            {
                SalaryID = s.Salary.SalaryID,
                Month = s.Salary.Month,
                SalaryYear = s.Salary.SalaryYear,
                EmployeeId = s.Salary.EmployeeId,
                FixedBasicValue = s.TDSValue
            }).ToList();
        }



        public async Task<bool> UpdateEmployeeTds(List<UpdateEmployeeTdsDto> dtos)
        {
            using var _SD_NemoDbContext = GetDbContext();
            using (var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    var employeeCtcIds = dtos.Select(d => d.EmployeeCtcId).Distinct().ToList();
                    var employeeCtcDetailIds = dtos.Select(d => d.EmployeeCtcDetailId).Distinct().ToList();
                    var ctcDetails = await _SD_NemoDbContext.EmployeeCtcDetails
                        .Where(e => employeeCtcIds.Contains(e.EmployeeCtcId) && employeeCtcDetailIds.Contains(e.EmployeeCtcDetailId))
                        .ToListAsync();
                    foreach (var dto in dtos)
                    {
                        var ctcDetail = ctcDetails.FirstOrDefault(e => e.EmployeeCtcId == dto.EmployeeCtcId && e.EmployeeCtcDetailId == dto.EmployeeCtcDetailId);
                        if (ctcDetail != null)
                        {
                            ctcDetail.Value = dto.Value;

                        }
                    }
                    var employeeIds = dtos.Select(d => d.EmployeeId).Distinct().ToList();
                    var statutoryIds = dtos.Select(d => d.EmployeeStatutoryIdentityNoId).Distinct().ToList();

                    var statutoryIdentities = await _SD_NemoDbContext.EmployeeStatutoryIdentityNos
                        .Where(e => employeeIds.Contains(e.EmployeeId) && statutoryIds.Contains(e.Id))
                        .ToListAsync();

                    foreach (var dto in dtos)
                    {
                        var statutoryIdentity = statutoryIdentities.FirstOrDefault(e => e.EmployeeId == dto.EmployeeId && e.Id == dto.EmployeeStatutoryIdentityNoId);       
                        if (statutoryIdentity != null)
                        {
                            statutoryIdentity.TDSRegime = dto.TdsRegime;
                        }
                    }
                    await _SD_NemoDbContext.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return true;
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw; 
                }
            }
        }

    }
}
