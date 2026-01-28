using EFCore.BulkExtensions;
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
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class PayRoll_DL : IPayRoll_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly ILogger<PayRoll_DL> _logger;
        public PayRoll_DL(SD_NemoDbContext SD_NemoDbContext, ILogger<PayRoll_DL> logger)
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
            
            var result = _SD_NemoDbContext.PayHeads
                .AsNoTracking()
                .Include(ph => ph.PayHeadDetails)
                .OrderBy(ph => ph.PayHeadName)
                .ToList();

            _logger.LogInformation("PayHeadList in DAl end here with Response{result}..", result);
            return result;
        }

        public async Task<PayHead> PayHeadById(Guid guidPayHeadId)
        {
            _logger.LogInformation("PayHeadById in DAl start here..{guidPayHeadId}", guidPayHeadId);

            var PayHeaddto = await _SD_NemoDbContext.PayHeads
                .AsNoTracking()
                .FirstOrDefaultAsync(ph => ph.PayHeadId == guidPayHeadId);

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
            
            var result = _SD_NemoDbContext.PayHeadDetails
                .AsNoTracking()
                .AsSplitQuery()
                .Include(P => P.PayHead)
                .OrderBy(p => p.PayHead != null ? p.PayHead.PayHeadName : string.Empty)
                .ToList();

            _logger.LogInformation("PayHeadDetailList in DAl end here with Response{result}", result);

            return result;
        }

        public async Task<PayHeadDetail> PayHeadDetailById(Guid guidPayHeadDetailId)
        {
            _logger.LogInformation("PayHeadDetailById in DAl start here ...");
            
            var PayHeadDetail = await _SD_NemoDbContext.PayHeadDetails
                .AsNoTracking()
                .Include(p => p.PayHead)
                .FirstOrDefaultAsync(p => p.PayHeadDetailId == guidPayHeadDetailId);
            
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

        //payheadcommanlist..............x........................x.......................x..................................x.............................x


        public async Task<List<PayHead>> PayHeadCommanList(Guid? companyBranchId = null)
        {
            _logger.LogInformation("PayHeadCommanList in DAL start here ...");
            
            var query = _SD_NemoDbContext.PayHeads
                .AsNoTracking()
                .AsSplitQuery()
                .Include(ph => ph.PayHeadGroup)
                    .ThenInclude(pg => pg.PayHeadGroupMappings)
                        .ThenInclude(m => m.companyBranch)
                .Include(ph => ph.PayHeadDetails)
                    .ThenInclude(s => s.PayHeadSlabs)
                        .ThenInclude(m => m.PayHeadSlabMappings)
                .Include(ph => ph.PayHeadDetails)
                    .ThenInclude(pd => pd.PayHeadCalculations)
                .AsQueryable();

            // Apply filtering before materialization
            if (companyBranchId.HasValue)
            {
                query = query.Where(ph => ph.PayHeadGroup.PayHeadGroupMappings
                    .Any(m => m.CompanyBranchId == companyBranchId.Value));
            }

            var result = await query
                .OrderBy(ph => ph.PayHeadGroup != null ? ph.PayHeadGroup.PayHeadGroupName : string.Empty)
                .ThenBy(ph => ph.SerialNumber)
                .ThenBy(ph => ph.PayHeadName)
                .ToListAsync();

            _logger.LogInformation("PayHeadCommanList in DAL end here ...");

            return result;
        }






        /// Payheadtemplate................x................................x.......................x


        public async Task<PayHeadTemplate> CreatePayHeadTemplateCommon(PayHeadTemplate payHeadTemplate)
        {
            Log.Information("Entering CreatePayHeadTemplateCommon in DatabaseLayer:{PayHeadTemplate}", payHeadTemplate);
            var result = await _SD_NemoDbContext.AddAsync(payHeadTemplate);
            _SD_NemoDbContext.SaveChanges();
            Log.Information("exiting CreatePayHeadTemplateCommon in DatabaseLayer:{PayHeadTemplate}", payHeadTemplate);
            return payHeadTemplate;
        }

        public async Task<List<PayHeadTemplate>> GetPayHeadTemplateIdsAndNames()
        {
            var result = await _SD_NemoDbContext.PayHeadTemplates
                         .Select(t => new PayHeadTemplate { PayHeadTemplateId = t.PayHeadTemplateId, PayHeadTemplateName = t.PayHeadTemplateName, Status = t.Status })
                         .ToListAsync();
            return result;
        }



        public async Task<List<Audit_PayHeadTemplate>> GetAudit_PayHeadTemplateAsync()
        {
            var data = await _SD_NemoDbContext.Audit_PayHeadTemplates
                .AsNoTracking()
                .ToListAsync();
            return data;
        }





        public async Task<List<Audit_PayHeadTemplate>> GetAudit_PayHeadTemplatebyidAsync(Guid id)
        {
            var data = await _SD_NemoDbContext.Audit_PayHeadTemplates
                .AsNoTracking()
                .Where(x => x.PayHeadTemplateId == id)
                .ToListAsync();
            return data;
        }



        public async Task<List<Audit_PayHeadTemplateDetail>> GetAudit_PayHeadTemplateDetailAsync()
        {
            var data = await _SD_NemoDbContext.Audit_PayHeadTemplateDetails
                .AsNoTracking()
                .ToListAsync();
            return data;
        }


        public async Task<List<Audit_PayHeadTemplateDetail>> GetAudit_PayHeadTemplatedetailsbyidAsync(Guid PayHeadTemplateDetailsId)
        {
            var data = await _SD_NemoDbContext.Audit_PayHeadTemplateDetails
                .AsNoTracking()
                .Where(x => x.PayHeadTemplateDetailsId == PayHeadTemplateDetailsId)
                .ToListAsync();
            return data;
        }









        public async Task<PayHeadTemplate> PayHeadTemplateCommanById(Guid PayHeadTemplateId)
        {
            var result = await _SD_NemoDbContext.PayHeadTemplates
                .AsNoTracking()
               .Include(T => T.PayHeadTemplateMappings)
                    .ThenInclude(Pm => Pm.PayHead)
                        .ThenInclude(D => D.PayHeadGroup)
                            .ThenInclude(pg => pg.PayHeadGroupMappings)
                                .ThenInclude(m => m.companyBranch)
               .Include(T => T.PayHeadTemplateMappings).ThenInclude(Pm => Pm.PayHead).ThenInclude(Pd => Pd.PayHeadDetails)
               .ThenInclude(S => S.PayHeadSlabs).ThenInclude(M => M.PayHeadSlabMappings).ThenInclude(H => H.PayHead)
               .Include(T => T.PayHeadTemplateMappings).ThenInclude(Pm => Pm.PayHead).ThenInclude(Pd => Pd.PayHeadDetails)
               .ThenInclude(P => P.PayHeadCalculations).ThenInclude(G => G.PayHead).ThenInclude(Ph => Ph.PayHeadGroup)
               .Include(T => T.PayHeadTemplateMappings)
               .ThenInclude(H => H.PayHeadTemplateDetails).ThenInclude(P => P.PayHead).ThenInclude(C => C.PayHeadGroup)
                .FirstOrDefaultAsync(x => x.PayHeadTemplateId == PayHeadTemplateId);
            return result;
        }


        public async Task<List<PayHeadTemplate>> PayHeadTemplateListCommon(Guid? companyBranchId = null)
        {
            var result = await _SD_NemoDbContext.PayHeadTemplates
                .AsNoTracking()
                 .Where(t => companyBranchId == null ||
                     t.PayHeadTemplateMappings.Any(m =>
                m.PayHead != null && m.PayHead.PayHeadGroup != null && 
                m.PayHead.PayHeadGroup.PayHeadGroupMappings != null &&
                m.PayHead.PayHeadGroup.PayHeadGroupMappings.Any(g =>
                    g.CompanyBranchId == companyBranchId)))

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
                            PayHead = pmt.PayHead != null ? new PayHead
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
                            PayHeadGroup = pmt.PayHead.PayHeadGroup != null ? new PayHeadGroup
                            {
                                PayHeadGroupId = pmt.PayHead.PayHeadGroup.PayHeadGroupId,
                                PayHeadGroupName = pmt.PayHead.PayHeadGroup.PayHeadGroupName,
                                SerialNumber = pmt.PayHead.PayHeadGroup.SerialNumber,
                                RoundedOff = pmt.PayHead.PayHeadGroup.RoundedOff,
                                EffectiveDate = pmt.PayHead.PayHeadGroup.EffectiveDate,
                                PayHeadGroupMappings = pmt.PayHead.PayHeadGroup.PayHeadGroupMappings != null ? pmt.PayHead.PayHeadGroup.PayHeadGroupMappings
                          .Select(g => new PayHeadGroupMapping
                          {
                              CompanyBranchId = g.CompanyBranchId,
                              companyBranch = g.companyBranch != null ? new CompanyBranch
                              {
                                  Id = g.companyBranch.Id,
                                  CompanyBranchName = g.companyBranch.CompanyBranchName
                              } : null
                          }).ToList() : new List<PayHeadGroupMapping>()
                            } : null,
                            PayHeadDetails = pmt.PayHead.PayHeadDetails != null ? pmt.PayHead.PayHeadDetails.Select(pd => new PayHeadDetail
                            {
                                PayHeadDetailId = pd.PayHeadDetailId,
                                CalculationType = pd.CalculationType,
                                PayHeadValue = pd.PayHeadValue,

                                PayHeadSlabs = pd.PayHeadSlabs != null ? pd.PayHeadSlabs.Select(s => new PayHeadSlab
                                {
                                    PayHeadSlabId = s.PayHeadSlabId,
                                    SlabCalculationType = s.SlabCalculationType,
                                    StartRange = s.StartRange,
                                    EndRange = s.EndRange,
                                    PayHeadSlabName = s.PayHeadSlabName,
                                    PayHeadSlabDisplayName = s.PayHeadSlabDisplayName,
                                    SlabValue = s.SlabValue,
                                    PayHeadSlabMappings = s.PayHeadSlabMappings != null ? s.PayHeadSlabMappings.Select(sm => new PayHeadSlabMapping
                                    {
                                        PayHeadSlabMappingId = sm.PayHeadSlabMappingId,
                                        PayHeadSlabId = sm.PayHeadSlabId,
                                        PayHeadId = sm.PayHeadId,
                                        PayHead = sm.PayHead != null ? new PayHead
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
                                        } : null
                                    }).ToList() : new List<PayHeadSlabMapping>()
                                }).ToList() : new List<PayHeadSlab>()
                            }).ToList() : new List<PayHeadDetail>()
                        } : null,
                        PayHeadTemplateDetails = pmt.PayHeadTemplateDetails != null ? pmt.PayHeadTemplateDetails.Select(ptd => new PayHeadTemplateDetail
                        {
                            PayHeadTemplateDetailsId = ptd.PayHeadTemplateDetailsId,
                            PayHeadTemplateId = ptd.PayHeadTemplateId,
                            PayHeadTemplateMappingId = ptd.PayHeadTemplateMappingId,
                            PayHead = ptd.PayHead != null ? new PayHead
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
                                PayHeadGroup = ptd.PayHead.PayHeadGroup != null ? new PayHeadGroup
                                {
                                    PayHeadGroupId = ptd.PayHead.PayHeadGroup.PayHeadGroupId,
                                    PayHeadGroupName = ptd.PayHead.PayHeadGroup.PayHeadGroupName,
                                    SerialNumber = ptd.PayHead.PayHeadGroup.SerialNumber,
                                    RoundedOff = ptd.PayHead.PayHeadGroup.RoundedOff,
                                    EffectiveDate = ptd.PayHead.PayHeadGroup.EffectiveDate,
                                } : null
                            } : null
                        }).ToList() : new List<PayHeadTemplateDetail>()
                    }).ToList()
                })
                .ToListAsync();




            var groupedResult = result
             .SelectMany(t => t.PayHeadTemplateMappings)
             .Where(pmt => pmt.PayHead != null && pmt.PayHead.PayHeadGroup != null)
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




        public List<PayHeadTemplate> PayHeadTemplateList(Guid? PayheadtemplateId = null)
        {
            IQueryable<PayHeadTemplate> query = _SD_NemoDbContext.PayHeadTemplates
                .AsNoTracking()
                .Include(t => t.PayHeadTemplateMappings)
                    .ThenInclude(m => m.PayHead)
                        .ThenInclude(ph => ph.PayHeadGroup)
                            .ThenInclude(pg => pg.PayHeadGroupMappings);

            if (PayheadtemplateId.HasValue)
            {
                query = query.Where(X => X.PayHeadTemplateId == PayheadtemplateId.Value);
            }

            var result = query
                .OrderBy(t => t.SerialNumber)
                .ToList();

            return result;
        }

        public async Task<PayHeadTemplate> PayHeadTemplateById(Guid guidPayHeadTemplateId)
        {
            var PayHeadTemplatedto = await _SD_NemoDbContext.PayHeadTemplates
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.PayHeadTemplateId == guidPayHeadTemplateId);

            return PayHeadTemplatedto;

        }
        //public async Task<PayHeadTemplate> PayHeadTemplateUpdate(PayHeadTemplate payHeadTemplate)
        //{
        //    _SD_NemoDbContext.Entry(payHeadTemplate).State = EntityState.Modified;
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return payHeadTemplate;
        //}

        public async Task<PayHeadTemplate> PayHeadTemplateUpdate(PayHeadTemplate payHeadTemplate)
        {
            var existingData = await _SD_NemoDbContext.PayHeadTemplates
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PayHeadTemplateId == payHeadTemplate.PayHeadTemplateId);

            if (existingData == null)
            {
                return null;
            }

            var beforeData = System.Text.Json.JsonSerializer.Serialize(existingData);

            _SD_NemoDbContext.Entry(payHeadTemplate).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            var afterData = System.Text.Json.JsonSerializer.Serialize(payHeadTemplate);

            var audit = new Audit_PayHeadTemplate
            {
                PayHeadTemplate_AuditId = Guid.NewGuid(),
                PayHeadTemplateId = payHeadTemplate.PayHeadTemplateId,
                SerialNumber = payHeadTemplate.SerialNumber,
                PayHeadTemplateName = payHeadTemplate.PayHeadTemplateName,
                PayHeadTemplateDescription = payHeadTemplate.PayHeadTemplateDescription,
                Status = payHeadTemplate.Status,
                ActionType = "UPDATE",
                BeforeData = beforeData,
                AfterData = afterData,
                ChangedBy = Environment.UserName,
                ChangedDate = DateTime.Now
            };

            await _SD_NemoDbContext.Audit_PayHeadTemplates.AddAsync(audit);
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
            await _SD_NemoDbContext.AddAsync(payHeadTemplateMappings);
            // Don't save here - let the caller save in batch
            return payHeadTemplateMappings;
        }

        public async Task<List<PayHeadTemplateMapping>> CreatePayHeadTemplateMappingsBatchAsync(List<PayHeadTemplateMapping> payHeadTemplateMappings)
        {
            await _SD_NemoDbContext.PayHeadTemplateMappings.AddRangeAsync(payHeadTemplateMappings);
            // Don't save here - let the caller save in batch
            return payHeadTemplateMappings;
        }


        public async Task<PayHeadTemplateMapping> PayHeadTemplateUpdate(PayHeadTemplateMapping payHeadTemplateMappings)
        {
            _SD_NemoDbContext.Entry(payHeadTemplateMappings).State = EntityState.Modified;
            // Don't save here - let the caller save in batch
            return payHeadTemplateMappings;
        }




        public List<PayHeadTemplateMapping> PayHeadTemplateMappingList(Guid PayheadtemplateId)
        {
            var result = _SD_NemoDbContext.PayHeadTemplateMappings
                .AsNoTracking()
                .Where(X => X.PayHeadTemplateId == PayheadtemplateId)
                .ToList();

            return result;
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
            foreach (var Data in payHeadTemplateDetailList)
            {
                var result = await _SD_NemoDbContext.AddAsync(Data);
                _SD_NemoDbContext.SaveChanges();
            }

            return payHeadTemplateDetailList;
        }

        public async Task<PayHeadTemplateDetail> CreatePayHeadTemplateonUpdate(PayHeadTemplateDetail payHeadTemplateDetailList)
        {
            await _SD_NemoDbContext.AddAsync(payHeadTemplateDetailList);
            // Don't save here - let the caller save in batch
            return payHeadTemplateDetailList;
        }

        public async Task<List<PayHeadTemplateDetail>> CreatePayHeadTemplateDetailsBatchAsync(List<PayHeadTemplateDetail> payHeadTemplateDetailList)
        {
            await _SD_NemoDbContext.PayHeadTemplateDetails.AddRangeAsync(payHeadTemplateDetailList);
            // Don't save here - let the caller save in batch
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
                .AsNoTracking()
                .AsSplitQuery()
                .Include(t => t.PayHeadTemplate)
                .Include(h => h.PayHead)
                    .ThenInclude(G => G.PayHeadGroup)
                .Include(pm => pm.PayHeadTemplateMapping)
                    .ThenInclude(P => P.PayHead)
                .Include(C => C.CustomFormula)
                .OrderBy(td => td.PayHeadTemplate != null ? td.PayHeadTemplate.SerialNumber : 0)
                .ToList();

            return result;
        }


        public async Task<PayHeadTemplateDetail> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId)
        {
            var PayHeadTemplateDetaildto = await _SD_NemoDbContext.PayHeadTemplateDetails
                .AsNoTracking()
                .AsSplitQuery()
                .Include(H => H.PayHead)
                .Include(C => C.CustomFormula)
                .Include(Pm => Pm.PayHeadTemplateMapping)
                    .ThenInclude(Ph => Ph.PayHead)
                .FirstOrDefaultAsync(X => X.PayHeadTemplateDetailsId == guidPayHeadTemplateDetailId);

            return PayHeadTemplateDetaildto;

        }

        //public async Task<PayHeadTemplateDetail> PayHeadTemplateUpdate(PayHeadTemplateDetail payHeadTemplateDetail)
        //{
        //    _SD_NemoDbContext.Entry(payHeadTemplateDetail).State = EntityState.Modified;
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return payHeadTemplateDetail;


        //}


        public async Task<PayHeadTemplateDetail> PayHeadTemplateUpdate(PayHeadTemplateDetail payHeadTemplateDetail)
        {
            Log.Information("Entering PayHeadTemplateUpdate for PayHeadTemplateDetail: {PayHeadTemplateDetail}", payHeadTemplateDetail);

            var existingData = await _SD_NemoDbContext.PayHeadTemplateDetails
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PayHeadTemplateDetailsId == payHeadTemplateDetail.PayHeadTemplateDetailsId);

            if (existingData == null)
            {
                Log.Warning("No existing PayHeadTemplateDetail found for ID: {PayHeadTemplateDetailsId}", payHeadTemplateDetail.PayHeadTemplateDetailsId);
                return null;
            }

            var options = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };

            var beforeData = System.Text.Json.JsonSerializer.Serialize(existingData, options);

            _SD_NemoDbContext.Entry(payHeadTemplateDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            var afterData = System.Text.Json.JsonSerializer.Serialize(payHeadTemplateDetail, options);

            var audit = new Audit_PayHeadTemplateDetail
            {
                PayHeadTemplateDetail_AuditId = Guid.NewGuid(),
                PayHeadTemplateDetailsId = payHeadTemplateDetail.PayHeadTemplateDetailsId,
                PayHeadTemplateId = payHeadTemplateDetail.PayHeadTemplateId,
                PayHeadTemplateMappingId = payHeadTemplateDetail.PayHeadTemplateMappingId,
                PayHeadId = payHeadTemplateDetail.PayHeadId,
                CustomFormulaId = payHeadTemplateDetail.CustomFormulaId,
                Status = payHeadTemplateDetail.Status,
                ActionType = "UPDATE",
                BeforeData = beforeData,
                AfterData = afterData,
                ChangedBy = Environment.UserName,
                ChangedDate = DateTime.Now
            };

            await _SD_NemoDbContext.Audit_PayHeadTemplateDetails.AddAsync(audit);
            await _SD_NemoDbContext.SaveChangesAsync();

            Log.Information("Exiting PayHeadTemplateUpdate successfully for PayHeadTemplateDetail: {PayHeadTemplateDetail}", payHeadTemplateDetail);
            return payHeadTemplateDetail;
        }

        //PayheadGroupComman....................x.........................................x.....................................x................x


        //public  List<PayHeadGroup> PayHeadGroupCommanList()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.PayHeadGroups.Include(C => C.PayHeadGroupMappings).ThenInclude(Cb => Cb.companyBranch).ToList();
        //}


        public async Task<List<PayHeadGroup>> PayHeadGroupCommanList()
        {
            _logger.LogInformation("PayHeadGroupCommanListAsync in DAL start here ...");

            var result = await _SD_NemoDbContext.PayHeadGroups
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
                }).FirstOrDefaultAsync();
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

        //public async Task<EmployeeEsiDetail> EmployeeEsiDetailUpdate(EmployeeEsiDetail employeeEsiDetail)
        //{
        //    _SD_NemoDbContext.Entry(employeeEsiDetail).State = EntityState.Modified;
        //    await _SD_NemoDbContext.SaveChangesAsync();

        //    return employeeEsiDetail;
        //}



        public async Task<List<Audit_EmployeeEsiDetail>> GetAudit_EmployeeEsiDetailAsync()
        {
            var data = await _SD_NemoDbContext.Audit_EmployeeEsiDetails
                .AsNoTracking()
                .ToListAsync();
            return data;
        }




       public async Task<List<Audit_EmployeeEsiDetail>> GetAudit_EmployeeEsiIdAsync(Guid id)
        {
            var data = await _SD_NemoDbContext.Audit_EmployeeEsiDetails
                .AsNoTracking()
                .Where(x => x.Id == id)
                .ToListAsync();
            return data;
        }










        public async Task<EmployeeEsiDetail> EmployeeEsiDetailUpdate(EmployeeEsiDetail employeeEsiDetail)
        {
            Log.Information("Entering EmployeeEsiDetailUpdate for EmployeeEsiDetail: {EmployeeEsiDetail}", employeeEsiDetail);

            var existingData = await _SD_NemoDbContext.EmployeeEsiDetails
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == employeeEsiDetail.Id);

            if (existingData == null)
            {
                Log.Warning("No existing EmployeeEsiDetail found for ID: {EmployeeEsiDetailId}", employeeEsiDetail.Id);
                return null;
            }

            var options = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };

            var beforeData = System.Text.Json.JsonSerializer.Serialize(existingData, options);

            _SD_NemoDbContext.Entry(employeeEsiDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            var afterData = System.Text.Json.JsonSerializer.Serialize(employeeEsiDetail, options);

            var audit = new Audit_EmployeeEsiDetail
            {
                Audit_EmployeeEsiDetailID = Guid.NewGuid(),
                Id = employeeEsiDetail.Id,
                EmployeeId = employeeEsiDetail.EmployeeId,
                EmployeeEsiEffectiveDate = employeeEsiDetail.EmployeeEsiEffectiveDate,
                IncludeEsiEmployerContributionInCtcOverruleCompanyValue = employeeEsiDetail.IncludeEsiEmployerContributionInCtcOverruleCompanyValue,
                ActionType = "UPDATE",
                BeforeData = beforeData,
                AfterData = afterData,
                ChangedBy = Environment.UserName,
                ChangedDate = DateTime.Now
            };

            await _SD_NemoDbContext.Audit_EmployeeEsiDetails.AddAsync(audit);
            await _SD_NemoDbContext.SaveChangesAsync();

            Log.Information("Exiting EmployeeEsiDetailUpdate successfully for EmployeeEsiDetail: {EmployeeEsiDetail}", employeeEsiDetail);
            return employeeEsiDetail;
        }






        public async Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailsId)
        {
            var EmployeeEsiDetailDelete = await _SD_NemoDbContext.EmployeeEsiDetails.FirstOrDefaultAsync(x => x.Id == GuidEmployeeEsiDetailsId);
            var result = _SD_NemoDbContext.EmployeeEsiDetails.Remove(EmployeeEsiDetailDelete);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        // EmployeeCtc........................x.......................x.................................x................................x............................x




        public async Task<EmployeeCtc> CreateEmployeeCtcComman(EmployeeCtc employeeCtc)
        {
            Log.Information("Entering CreateEmployeeCtcComman in DL: {EmployeeCtc}", employeeCtc);

            await _SD_NemoDbContext.EmployeeCtcs.AddAsync(employeeCtc);
            await _SD_NemoDbContext.SaveChangesAsync();

            var audit = new Audit_EmployeeCTC
            {
                AuditId = Guid.NewGuid(),
                EmployeeCtcId = employeeCtc.EmployeeCtcId,
                SerialNumber = employeeCtc.SerialNumber,
                PayHeadTemplateId = employeeCtc.PayHeadTemplateId,
                EmployeeId = employeeCtc.EmployeeId,
                EffectiveDate = employeeCtc.EffectiveDate,
                CtcAmount = employeeCtc.CtcAmount,
                MonthlyCtcAmount = employeeCtc.MonthlyCtcAmount,
                Status = employeeCtc.Status,
                ActionType = "INSERT",
                BeforeData = null,
                AfterData = System.Text.Json.JsonSerializer.Serialize(employeeCtc),
                ChangedBy = Environment.UserName,
                ChangedDate = DateTime.Now
            };

            await _SD_NemoDbContext.Audit_EmployeeCTCs.AddAsync(audit);
            await _SD_NemoDbContext.SaveChangesAsync();

            Log.Information("Exiting CreateEmployeeCtcComman in DL: {EmployeeCtc}", employeeCtc);
            return employeeCtc;
        }



        public async Task<List<EmployeeCtc>> GetOldEmployeeCtcAsync(DateTime cutoffDate)
        {
            return await _SD_NemoDbContext.EmployeeCtcs
                .Where(e => e.CreatedDate < cutoffDate)
                .ToListAsync();
        }

        //=========ctchistory----------
        public async Task AddHistoryRecordsAsync(List<Hist_Employeectc> historyData)
        {
            await _SD_NemoDbContext.Hist_Employeectcs.AddRangeAsync(historyData);
        }

        public void RemoveOldCtcs(List<EmployeeCtc> oldContacts)
        {
            _SD_NemoDbContext.EmployeeCtcs.RemoveRange(oldContacts);
        }

        public async Task SaveChangesAsync()
        {
            await _SD_NemoDbContext.SaveChangesAsync();
        }

            public async Task<List<Hist_Employeectc>> GetAllHist_ctcdata ()
            {
                 var data = await _SD_NemoDbContext.Hist_Employeectcs.ToListAsync();
                return data;
            }


        public async Task<List<Hist_Employeectc>> GetAllHist_EmployeeCtcData()
        {
            var histData = _SD_NemoDbContext.Hist_Employeectcs
                .Select(x => new Hist_Employeectc
                {
                    TableName = "Hist_Employeectc",
                    EmployeeCtcId = x.EmployeeCtcId,
                    SerialNumber = x.SerialNumber,
                    PayHeadTemplateId = x.PayHeadTemplateId,
                    EmployeeId = x.EmployeeId,
                    EffectiveDate = x.EffectiveDate,
                    CtcAmount = x.CtcAmount,
                    MonthlyCtcAmount = x.MonthlyCtcAmount,
                    Status = x.Status,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate,
                    CreatedBy = x.CreatedBy,
                    ModifiedBy = x.ModifiedBy,
                    ArchivedOn = x.ArchivedOn
                });

            var currentData = _SD_NemoDbContext.EmployeeCtcs
                .Select(x => new Hist_Employeectc
                {
                    TableName = "EmployeeCtc",
                    EmployeeCtcId = x.EmployeeCtcId,
                    SerialNumber = x.SerialNumber,
                    PayHeadTemplateId = x.PayHeadTemplateId,
                    EmployeeId = x.EmployeeId,
                    EffectiveDate = x.EffectiveDate,
                    CtcAmount = x.CtcAmount,
                    MonthlyCtcAmount = x.MonthlyCtcAmount,
                    Status = x.Status,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate,
                    CreatedBy = x.CreatedBy,
                    ModifiedBy = x.ModifiedBy,
                    ArchivedOn = DateTime.MinValue
                });

            var result = await histData
                .Union(currentData)
                .ToListAsync();

            return result;
        }


        //--------ctcdetails
        public async Task<List<EmployeeCtcDetail>> GetOldEmployeeCtcdetailAsync(DateTime cutoffDate)
        {
            return await _SD_NemoDbContext.EmployeeCtcDetails
                .Where(e => e.CreatedDate < cutoffDate)
                .ToListAsync();
        }


        public async Task AddHistoryRecordsAsync(List<Hist_EmployeeCtcDetail> historyData)
        {
            await _SD_NemoDbContext.Hist_EmployeeCtcDetails.AddRangeAsync(historyData);
        }

        public void RemoveOldCtcdetails(List<EmployeeCtcDetail> oldContacts)
        {
            _SD_NemoDbContext.EmployeeCtcDetails.RemoveRange(oldContacts);
        }

        public async Task<List<Hist_EmployeeCtcDetail>> GetAllHist_ctcdetails()
        {
            var data = await _SD_NemoDbContext.Hist_EmployeeCtcDetails.ToListAsync();
            return data;
        }


        public async Task<List<Hist_EmployeeCtcDetail>> GetAllHist_EmployeeCtcDetail()
        {
            var histData = _SD_NemoDbContext.Hist_EmployeeCtcDetails
                .Select(x => new Hist_EmployeeCtcDetail
                {
                    TableName = "Hist_EmployeeCtcDetails",
                    EmployeeCtcDetailId = x.EmployeeCtcDetailId,
                    EmployeeCtcId = x.EmployeeCtcId,
                    PayHeadId = x.PayHeadId,
                    Value = x.Value,
                    Status = x.Status,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate,
                    CreatedBy = x.CreatedBy,
                    ModifiedBy = x.ModifiedBy,
                    ArchivedOn = x.ArchivedOn
                    
                });

            var currentData = _SD_NemoDbContext.EmployeeCtcDetails
                .Select(x => new Hist_EmployeeCtcDetail
                {
                    TableName = "EmployeeCtcDetails",
                    EmployeeCtcDetailId = x.EmployeeCtcDetailId,
                    EmployeeCtcId = x.EmployeeCtcId,
                    PayHeadId = x.PayHeadId,
                    Value = x.Value,
                    Status = x.Status,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate,
                    CreatedBy = x.CreatedBy,
                    ModifiedBy = x.ModifiedBy,
                    ArchivedOn = DateTime.MinValue
                  
                });


            var result = await histData
                .Union(currentData)
                .ToListAsync();

            return result;

        }





    

    //-----------salary------------

    public async Task<List<Salary>> GetOldEmployeeSalaryAsync(DateTime cutoffDate)
        {
            return await _SD_NemoDbContext.Salaries
                .Where(e => e.CreatedDate < cutoffDate)
                .ToListAsync();
        }


        public async Task AddHistoryRecordsAsync(List<Hist_Salary> historyData)
        {
            await _SD_NemoDbContext.Hist_Salaries.AddRangeAsync(historyData);
        }

        public void RemoveOldSalary(List<Salary> oldContacts)
        {
            _SD_NemoDbContext.Salaries.RemoveRange(oldContacts);
        }

        public async Task<List<Hist_Salary>> GetAllHist_Salary()
        {
            var data = await _SD_NemoDbContext.Hist_Salaries.ToListAsync();
            return data;
        }


        public async Task<List<Hist_Salary>> GetAllHist_EmployeeSalary()
        {
            var histData = _SD_NemoDbContext.Hist_Salaries
                .Select(x => new Hist_Salary
                {
                    TableName = "Hist_Salaries",
                    SalaryID = x.SalaryID,
                    EmployeeId = x.EmployeeId,
                    UtilityFinancialYearId = x.UtilityFinancialYearId,
                    Month = x.Month,
                    SalaryYear = x.SalaryYear,
                    MonthlySalaryAmount = x.MonthlySalaryAmount,
                    MonthlySalaryDeduction = x.MonthlySalaryDeduction,
                    MonthlySalaryNetAmount = x.MonthlySalaryNetAmount,
                    TotalSalary = x.TotalSalary,
                    BranchId = x.BranchId,
                    EmployeeAttendanceId = x.EmployeeAttendanceId,
                    EmployeeBankDetailId = x.EmployeeBankDetailId,
                    MinimumWagesCategoryId = x.MinimumWagesCategoryId,
                    ArchivedOn = x.ArchivedOn,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate,
                    CreatedBy = x.CreatedBy,
                    ModifiedBy = x.ModifiedBy,
                });

            var currentData = _SD_NemoDbContext.Salaries
                .Select(x => new Hist_Salary
                {
                    TableName = "Salaries",
                    SalaryID = x.SalaryID,
                    EmployeeId = x.EmployeeId,
                    UtilityFinancialYearId = x.UtilityFinancialYearId,
                    Month = x.Month,
                    SalaryYear = x.SalaryYear,
                    MonthlySalaryAmount = x.MonthlySalaryAmount,
                    MonthlySalaryDeduction = x.MonthlySalaryDeduction,
                    MonthlySalaryNetAmount = x.MonthlySalaryNetAmount,
                    TotalSalary = x.TotalSalary,
                    BranchId = x.BranchId,
                    EmployeeAttendanceId = x.EmployeeAttendanceId,
                    EmployeeBankDetailId = x.EmployeeBankDetailId,
                    MinimumWagesCategoryId = x.MinimumWagesCategoryId,
                    ArchivedOn = DateTime.MinValue,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate,
                    CreatedBy = x.CreatedBy,
                    ModifiedBy = x.ModifiedBy,
                });

            var result = await histData
                .Union(currentData)
                .ToListAsync();

            return result;
        }


        //---------------salarydetails-----

        public async Task<List<SalaryDetail>> GetOldEmployeeSalarydetailAsync(DateTime cutoffDate)
        {
            return await _SD_NemoDbContext.SalaryDetails
                .Where(e => e.CreatedDate < cutoffDate)
                .ToListAsync();
        }


        public async Task AddHistoryRecordsAsync(List<Hist_Salarydetails> historyData)
        {
            await _SD_NemoDbContext.Hist_Salarydetails.AddRangeAsync(historyData);
        }

        public void RemoveOldSalarydetails(List<SalaryDetail> oldContacts)
        {
            _SD_NemoDbContext.SalaryDetails.RemoveRange(oldContacts);
        }


        public async Task<List<Hist_Salarydetails>> GetAllHist_Salarydetails()
        {
            var data = await _SD_NemoDbContext.Hist_Salarydetails.ToListAsync();
            return data;
        }

        public async Task<List<Hist_Salarydetails>> GetAllEmployeeHist_Salarydetails()
        {
            var histData = _SD_NemoDbContext.Hist_Salarydetails
                .Select(x => new Hist_Salarydetails
                {
                    SalaryDetailId = x.SalaryDetailId,
                    Amount = x.Amount,
                    SalaryID = x.SalaryID,
                    PayHeadId = x.PayHeadId,
                    EmployeeCtcDetailId = x.EmployeeCtcDetailId,
                    EmployeeCtcDetail = x.EmployeeCtcDetail,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate,
                    CreatedBy = x.CreatedBy,
                    ModifiedBy = x.ModifiedBy,
                    ArchivedOn = x.ArchivedOn
                });

            var originalData = _SD_NemoDbContext.SalaryDetails
                .Select(x => new Hist_Salarydetails
                {
                    SalaryDetailId = x.SalaryDetailId,
                    Amount = x.Amount,
                    SalaryID = x.SalaryID,
                    PayHeadId = x.PayHeadId,
                    EmployeeCtcDetailId = x.EmployeeCtcDetailId,
                    EmployeeCtcDetail = x.EmployeeCtcDetail,
                    CreatedDate = x.CreatedDate,
                    ModifiedDate = x.ModifiedDate,
                    CreatedBy = x.CreatedBy,
                    ModifiedBy = x.ModifiedBy,
                    ArchivedOn = DateTime.MinValue
                });

            var result = await histData
                .Union(originalData)
                .ToListAsync();

            return result;
        }



        //----------------------------end history---------

        public async Task<List<EmployeeCtc>> GetActiveEmployeeCtcsByEmployeeIds(List<Guid> employeeIds)
        {
            return await _SD_NemoDbContext.EmployeeCtcs
                .Where(c => employeeIds.Contains(c.EmployeeId) && c.Status == 1)
                .ToListAsync();
        }

        // Bulk update status to inactive
        public async Task BulkInactiveEmployeeCtcs(List<EmployeeCtc> ctcRecords)
        {
            foreach (var ctc in ctcRecords)
            {
                ctc.Status = 0;
            }
            await _SD_NemoDbContext.BulkUpdateAsync(ctcRecords, options =>
            {
                // Update only Status and Modified columns optionally
                options.PropertiesToInclude = new List<string> { "Status", "ModifiedBy", "ModifiedDate" };
            });
        }

        // Bulk insert EmployeeCtc
        public async Task<List<EmployeeCtc>> BulkCreateMultipleEmployeeCtc(List<EmployeeCtc> employeeCtcs)
        {
            await _SD_NemoDbContext.BulkInsertAsync(employeeCtcs);
            return employeeCtcs;
        }

        // Bulk insert EmployeeCtcDetail
        public async Task BulkCreateEmployeeCtcDetails(List<EmployeeCtcDetail> employeeCtcDetails)
        {
            if (employeeCtcDetails.Any())
                await _SD_NemoDbContext.BulkInsertAsync(employeeCtcDetails);
        }





        public async Task<List<EmployeeCtcDetail>> CreateEmployeeCtcDetailComman(List<EmployeeCtcDetail> employeeCtcDetails)
        {
            Log.Information("Entering CreateEmployeeCtcDetailComman in DL with data: {@EmployeeCtcDetails}", employeeCtcDetails);

            await _SD_NemoDbContext.EmployeeCtcDetails.AddRangeAsync(employeeCtcDetails);
            await _SD_NemoDbContext.SaveChangesAsync();

            Log.Information("Exiting CreateEmployeeCtcDetailComman in DL with data: {@EmployeeCtcDetails}", employeeCtcDetails);
            return employeeCtcDetails;
        }





        public async Task<EmployeeCtc> EmployeeCtcUpdateComman(EmployeeCtc employeeCtc)
        {
            Log.Information("Entering EmployeeCtcUpdateComman in DL: {EmployeeCtc}", employeeCtc);

            var existingData = await _SD_NemoDbContext.EmployeeCtcs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EmployeeCtcId == employeeCtc.EmployeeCtcId);

            if (existingData == null)
            {
                Log.Warning("No existing EmployeeCtc found for ID: {EmployeeCtcId}", employeeCtc.EmployeeCtcId);
                return null;
            }

            var beforeData = System.Text.Json.JsonSerializer.Serialize(existingData);

            _SD_NemoDbContext.Entry(employeeCtc).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            var afterData = System.Text.Json.JsonSerializer.Serialize(employeeCtc);

            var audit = new Audit_EmployeeCTC
            {
                AuditId = Guid.NewGuid(),
                EmployeeCtcId = employeeCtc.EmployeeCtcId,
                SerialNumber = employeeCtc.SerialNumber,
                PayHeadTemplateId = employeeCtc.PayHeadTemplateId,
                EmployeeId = employeeCtc.EmployeeId,
                EffectiveDate = employeeCtc.EffectiveDate,
                CtcAmount = employeeCtc.CtcAmount,
                MonthlyCtcAmount = employeeCtc.MonthlyCtcAmount,
                Status = employeeCtc.Status,
                ActionType = "UPDATE",
                BeforeData = beforeData,
                AfterData = afterData,
                ChangedBy = Environment.UserName,
                ChangedDate = DateTime.Now
            };

            await _SD_NemoDbContext.Audit_EmployeeCTCs.AddAsync(audit);
            await _SD_NemoDbContext.SaveChangesAsync();



            Log.Information("Exiting EmployeeCtcUpdateComman in DL: {EmployeeCtc}", employeeCtc);
            return employeeCtc;
        }



        public async Task<List<Audit_EmployeeCTC>> GetAuditemployeectcsAsync()
        {
            var data =  await _SD_NemoDbContext.Audit_EmployeeCTCs
                .AsNoTracking()
                .ToListAsync();
            return data;
        }



        public async Task<List<Audit_EmployeeCTC>> GetAudit_Audit_EmployeeCtcIdAsync(Guid id)
        {
            var data =  await _SD_NemoDbContext.Audit_EmployeeCTCs
                .AsNoTracking()
                .Where(x => x.EmployeeCtcId == id)
                .ToListAsync();
            return data;
        }


        public async Task<List<Audit_EmployeeCtcDetail>> GetAudit_EmployeeCtcDetails()
        {
            var data =  await _SD_NemoDbContext.Audit_EmployeeCtcDetails
                .AsNoTracking()
                .ToListAsync();
            return data;
        }


        public async Task<List<Audit_EmployeeCtcDetail>> GetAudit_Audit_EmployeeCtcDetailIdAsync(Guid id)
        {
            return await _SD_NemoDbContext.Audit_EmployeeCtcDetails
                .AsNoTracking()
                .Where(x => x.EmployeeCtcDetailId == id)
                .ToListAsync();
        }



        public async Task<List<EmployeeCtcDetail>> EmployeeCtcDetailUpdateComman(List<EmployeeCtcDetail> employeeCtcDetails)
        {
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };

            foreach (var data in employeeCtcDetails)
            {
                var existingData = await _SD_NemoDbContext.EmployeeCtcDetails
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.EmployeeCtcDetailId == data.EmployeeCtcDetailId);

                if (existingData == null)
                    continue; 

                var beforeData = System.Text.Json.JsonSerializer.Serialize(existingData, jsonOptions);

                _SD_NemoDbContext.Entry(data).State = EntityState.Modified;
            }

            await _SD_NemoDbContext.SaveChangesAsync();

            foreach (var data in employeeCtcDetails)
            {
                var beforeData = System.Text.Json.JsonSerializer.Serialize(data, jsonOptions);
                var afterData = System.Text.Json.JsonSerializer.Serialize(data, jsonOptions);

                var audit = new Audit_EmployeeCtcDetail
                {
                    AuditId = Guid.NewGuid(),
                    EmployeeCtcDetailId = data.EmployeeCtcDetailId,
                    EmployeeCtcId = data.EmployeeCtcId,
                    PayHeadId = data.PayHeadId,
                    Value = data.Value,
                    Status = data.Status,
                    ActionType = "UPDATE",
                    BeforeData = beforeData,
                    AfterData = afterData,
                    ChangedBy = Environment.UserName,
                    ChangedDate = DateTime.Now
                };

                await _SD_NemoDbContext.Audit_EmployeeCtcDetails.AddAsync(audit);
            }

            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeCtcDetails;
        }




        public async Task<List<EmployeeCtc>> EmployeeCtcCommanList(Guid? companyBranchId = null)
{
    // Step 1: Fetch Main Entities (Roots)
    var query = _SD_NemoDbContext.EmployeeCtcs
        .AsNoTracking()
        .Where(ctc => ctc.Status == 1); // Active CTCs

    if (companyBranchId != null && companyBranchId != Guid.Empty)
    {
        query = query.Where(ctc => ctc.EmployeeBasicDetail.CompanyBranchId == companyBranchId);
    }

    var employeeCtcs = await query.Select(ctc => new EmployeeCtc
    {
        EmployeeCtcId = ctc.EmployeeCtcId,
        CtcAmount = ctc.CtcAmount,
        MonthlyCtcAmount = ctc.MonthlyCtcAmount,
        EffectiveDate = ctc.EffectiveDate,
        Status = ctc.Status,

        // Only project necessary Basic Detail fields
        EmployeeBasicDetail = new EmployeeBasicDetail
        {
            EmployeeId = ctc.EmployeeBasicDetail.EmployeeId,
            EmployeeFirstName = ctc.EmployeeBasicDetail.EmployeeFirstName,
            EmployeeMiddleName = ctc.EmployeeBasicDetail.EmployeeMiddleName,
            EmployeeLastName = ctc.EmployeeBasicDetail.EmployeeLastName,
            EmployeeCode = ctc.EmployeeBasicDetail.EmployeeCode,
            Status = ctc.EmployeeBasicDetail.Status
        },

        PayHeadTemplate = new PayHeadTemplate
        {
            PayHeadTemplateId = ctc.PayHeadTemplate.PayHeadTemplateId,
            SerialNumber = ctc.PayHeadTemplate.SerialNumber,
            PayHeadTemplateName = ctc.PayHeadTemplate.PayHeadTemplateName,
            Status = ctc.PayHeadTemplate.Status
        }
    }).ToListAsync();

    if (!employeeCtcs.Any())
    {
        return employeeCtcs;
    }

    // Step 2: Fetch "Skinny" Details - NO deep object projection here to minimize payload.
    // Use the same filter criteria (Join) to avoid passing thousands of IDs.
    var detailsQuery = _SD_NemoDbContext.EmployeeCtcDetails
        .AsNoTracking()
        .Where(d => d.Status == 1 && d.EmployeeCtc.Status == 1);

    if (companyBranchId != null && companyBranchId != Guid.Empty)
    {
        detailsQuery = detailsQuery.Where(d => d.EmployeeCtc.EmployeeBasicDetail.CompanyBranchId == companyBranchId);
    }

    // Only select FKs and Values
    var skinnyDetails = await detailsQuery.Select(detail => new
    {
        detail.EmployeeCtcDetailId,
        detail.EmployeeCtcId,
        detail.Value,
        detail.Status,
        detail.PayHeadId // We need this to link to the Master PayHead
    }).ToListAsync();

    if (!skinnyDetails.Any())
    {
        return employeeCtcs;
    }

    // Step 3: Fetch Shared "Reference Data" (PayHeads)
    // PayHeads are reference data; there are few distinct ones (e.g. 20-50), but appearing thousands of times.
    // Fetching them once and reusing objects saves massive DB IO and serialization cost.
    var distinctPayHeadIds = skinnyDetails.Select(x => x.PayHeadId).Distinct().ToList();

    var payHeads = await _SD_NemoDbContext.PayHeads
        .AsNoTracking()
        .Where(ph => distinctPayHeadIds.Contains(ph.PayHeadId))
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
                Status = ph.PayHeadGroup.Status
            }
        })
        .ToListAsync();

    var payHeadLookup = payHeads.ToDictionary(ph => ph.PayHeadId);

    // Step 4: Hydrate and Stitch
    var finalDetails = new List<EmployeeCtcDetail>(skinnyDetails.Count);

    foreach (var d in skinnyDetails)
    {
        if (payHeadLookup.TryGetValue(d.PayHeadId, out var ph))
        {
            // Create the object in memory
            finalDetails.Add(new EmployeeCtcDetail
            {
                EmployeeCtcDetailId = d.EmployeeCtcDetailId,
                EmployeeCtcId = d.EmployeeCtcId,
                Value = d.Value,
                Status = d.Status,
                PayHeadId = d.PayHeadId,
                PayHead = ph // Reuse the same PayHead reference
            });
        }
    }

    var detailsLookupByCtc = finalDetails.ToLookup(d => d.EmployeeCtcId);

    foreach (var ctc in employeeCtcs)
    {
        ctc.EmployeeCtcDetails = detailsLookupByCtc[ctc.EmployeeCtcId].ToList();
    }

    return employeeCtcs;
}




        public async Task<List<EmployeeCtc>> EmployeeCtcCommanAllList(Guid? companyBranchId = null)
        {
            var query = _SD_NemoDbContext.EmployeeCtcs
                .AsNoTracking()
                .Include(ctc => ctc.EmployeeBasicDetail)
                .Include(ctc => ctc.PayHeadTemplate)
                .AsQueryable();

            if (companyBranchId != null && companyBranchId != Guid.Empty)
            {
                query = query.Where(ctc => ctc.EmployeeBasicDetail.CompanyBranchId == companyBranchId);
            }

            return await query.ToListAsync(); 
        }



        public async Task<List<EmployeeCtcDetail>> GetBasicAndDAByEmployeeAsync(Guid employeeId)
        {
            return await _SD_NemoDbContext.EmployeeCtcDetails
                .Include(x => x.PayHead)
                .Include(x => x.EmployeeCtc)
                .Where(x => x.EmployeeCtc.EmployeeId == employeeId
                            && x.Status == 1
                            && (x.PayHead.PayHeadName == "Basic" || x.PayHead.PayHeadName == "DA"))
                .ToListAsync();
        }





        public async Task<EmployeeCtc> EmployeeCtcCommanById(Guid EmployeeCtcById)
        {

            var result = await _SD_NemoDbContext.EmployeeCtcs
            .AsNoTracking()
            .Include(p => p.EmployeeBasicDetail)
            .Include(d => d.EmployeeCtcDetails)
                .ThenInclude(h => h.PayHead)
                    .ThenInclude(g => g.PayHeadGroup)
            .Include(e => e.PayHeadTemplate)
            .FirstOrDefaultAsync(x => x.EmployeeCtcId == EmployeeCtcById);

            return result;
        }






        public async Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeCtcId)
        {
            var EmployeeCtcDelete = await _SD_NemoDbContext.EmployeeCtcs.FirstOrDefaultAsync(x => x.EmployeeCtcId == GuidEmployeeCtcId);
            var result = _SD_NemoDbContext.EmployeeCtcs.Remove(EmployeeCtcDelete);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //=================================TDS===================================

        public async Task<List<EmployeeCtc>> GetEmployeesWithTDSAsync(Guid? companyBranchId = null)
        {
            var result = await _SD_NemoDbContext.EmployeeCtcs
                .Where(e =>
                  e.Status == 1 &&
                    (companyBranchId == null || companyBranchId == Guid.Empty || e.EmployeeBasicDetail.CompanyBranchId == companyBranchId) &&
               e.EmployeeCtcDetails.Any(d => d.PayHead.PayHeadName.Contains("TDS")) &&
               e.EmployeeBasicDetail.EmployeeStatutoryIdentityNo.Any(s => !string.IsNullOrEmpty(s.EmployeePanno)))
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
                    Status = e.Status,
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
                        .Where(d => d.PayHead.PayHeadName.Contains("TDS"))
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
            var result =  _SD_NemoDbContext.UtilityFinancialYears.FirstOrDefault(fy => fy.UtilityFinancialYearId == financialYearId);
            return result;
        }


        public List<(int Year, int Month)> GetYearMonthRange(string startingYearMonth, string endingYearMonth)
        {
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


        //public async Task<Guid?> APIEmployeeExists(string employeeCode)
        //{
        //    var employeeId = await _SD_NemoDbContext.EmployeeBasicDetails
        //        .Where(e => e.EmployeeCode == employeeCode && e.Status == 1)
        //        .Select(e => (Guid?)e.EmployeeId)
        //        .FirstOrDefaultAsync();

        //    return employeeId;
        //}


        //public async Task<List<EmployeeBasicShortViewDto>> GetEmployeesByBranchId(Guid branchId)
        //{
        //    return await _SD_NemoDbContext.EmployeeBasicDetails
        //        .Where(e => e.CompanyBranchId == branchId && e.Status == 1)
        //        .Select(e => new EmployeeBasicShortViewDto
        //        {
        //            EmployeeId = e.EmployeeId,
        //            EmployeeCode = e.EmployeeCode,
        //            EmployeeFirstName = e.EmployeeFirstName
        //        })
        //        .ToListAsync();
        //}
        public async Task<List<string>> GetExistingEmployeeCodesAsync(List<string> employeeCodes)
        {
            var matchedCodes = await _SD_NemoDbContext.EmployeeBasicDetails
                .Where(e => employeeCodes.Contains(e.EmployeeCode) && e.Status == 1)
                .Select(e => e.EmployeeCode)
                .ToListAsync();

            return matchedCodes;
        }



        public async Task<Guid?> EmployeeCTCExist(Guid employeeId)
        {
            var ctc = await _SD_NemoDbContext.EmployeeCtcs
                .Where(c => c.EmployeeId == employeeId && c.Status == 1)
                .Select(e => (Guid?) e.EmployeeCtcId)
                .FirstOrDefaultAsync();

            return ctc;
        }




        public async Task<bool> InactiveCurrentCTC(Guid employeeCtcId)
        {
            var ctcRecord = await _SD_NemoDbContext.EmployeeCtcs
                .FirstOrDefaultAsync(e => e.EmployeeCtcId == employeeCtcId && e.Status == 1);

            if (ctcRecord != null)
            {
                ctcRecord.Status = 0;
                _SD_NemoDbContext.EmployeeCtcs.Update(ctcRecord);
                await _SD_NemoDbContext.SaveChangesAsync();
                return true;
            }

            return false; 
        }

        public async Task<EmployeePfDetail> GetEmployeePfDetailByEmployeeId(Guid employeeId)
        {
            return await _SD_NemoDbContext.EmployeePfDetails
                .AsNoTracking()
                .Where(x => x.EmployeeId == employeeId && x.Status == 1) // Assuming Status 1 is active
                .OrderByDescending(x => x.CreatedDate) // Get latest if multiple?
                .FirstOrDefaultAsync();
        }




    }
}
