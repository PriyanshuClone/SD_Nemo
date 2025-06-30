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
    public class BankMaster_DL : IBankMaster_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly ILogger<BankMaster_DL> _logger;
        public BankMaster_DL(SD_NemoDbContext SD_NemoDbContext, ILogger<BankMaster_DL> logger)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
            _logger = logger;
        }
        public async Task<BankMaster> CreateBankMaster(BankMaster bankMaster)
        {
            _logger.LogInformation("CreateBankMaster in DAl start here..");
            var result = await _SD_NemoDbContext.AddAsync(bankMaster);
            _SD_NemoDbContext.SaveChanges();

            _logger.LogInformation("CreateBankMaster in DAl end here..");

            return bankMaster;
        }

        public List<BankMaster> BankMasterList()
        {
            _logger.LogInformation("BankMasterList in DAl start here..");

            var result = _SD_NemoDbContext;

            _logger.LogInformation("BankMasterList in DAl end here..");

            return result.BankMasters.Include(C => C.Country).Include(S => S.State).Include(t => t.City).Include(C => C.Currency)
                .ToList();


        }

        public async Task<BankMaster> BankMasterById(Guid BankMasterId)
        {
            _logger.LogInformation("BankMasterId in DAl start here..");


            var bank = await _SD_NemoDbContext.BankMasters.Include(C => C.Country).Include(S => S.State).Include(t => t.City).Include(C => C.Currency)
               .FirstOrDefaultAsync(x => x.BankMasterId == BankMasterId);

            _logger.LogInformation("BankMasterId in DAl end here..");

            return bank;

        }
        public async Task<BankMaster> UpdateBankMaster(BankMaster bank)
        {
            _logger.LogInformation("UpdateBankMaster in DAl start here..");

            _SD_NemoDbContext.Entry(bank).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("UpdateBankMaster in DAl end here..");

            return bank;
        }

        public async Task<bool> DeleteBankMaster(Guid BankMasterId)
        {
            _logger.LogInformation("DeleteBankMaster in DAl start here..");

            var BankToDelet = await _SD_NemoDbContext.BankMasters.FirstOrDefaultAsync(x => x.BankMasterId == BankMasterId);
            var result = _SD_NemoDbContext.BankMasters.Remove(BankToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DeleteBankMaster in DAl end here..");

            return true;
        }
        //Annual Component...............x....................x..............................x............................x.............................x................x


        public async Task<AnnualComponents> CreateAnnualComponet(AnnualComponents annualComponents)
        {
            _logger.LogInformation("CreateBankMaster in DAl start here..");
            var result = await _SD_NemoDbContext.AddAsync(annualComponents);
            _SD_NemoDbContext.SaveChanges();

            _logger.LogInformation("CreateBankMaster in DAl end here..");

            return annualComponents;
        }


        public List<AnnualComponents> AnnualComponetList()
        {

            var result = _SD_NemoDbContext;


            return result.AnnualComponents
                .Include(C => C.EmployeeBasicDetail).ThenInclude(S => S.Department)
                .Include(f => f.UtilityFinancialYear)
                .ToList();


        }



        public async Task<bool> DeleteAnnualComponet(Guid AnnualComponentsId)
        {

            var BankToDelet = await _SD_NemoDbContext.AnnualComponents.FirstOrDefaultAsync(x => x.AnnualComponentsId == AnnualComponentsId);
            var result = _SD_NemoDbContext.AnnualComponents.Remove(BankToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();


            return true;
        }


        public async Task<List<EmployeeCtc>> GetEmployeesForAnnualComponnt()
        {
            var result = await _SD_NemoDbContext.EmployeeCtcs
                 .Where(e => e.Status == 1) // Filter for active CTC

                .Include(e => e.EmployeeBasicDetail)
                                    .ThenInclude(emp => emp.Department)

                //.Include(e => e.EmployeeBasicDetail)
                //.ThenInclude(emp => emp.Designation)

                //.Include(e => e.EmployeeBasicDetail)
                //.ThenInclude(emp => emp.EmployeeStatutoryIdentityNo)
                .Select(e => new EmployeeCtc
                {
                    EmployeeCtcId = e.EmployeeCtcId,
                    EmployeeId = e.EmployeeId,
                    SerialNumber = e.SerialNumber,
                    EffectiveDate = e.EffectiveDate,
                    //CtcAmount = e.CtcAmount,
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
                        //EmployeeStatutoryIdentityNo = e.EmployeeBasicDetail.EmployeeStatutoryIdentityNo
                        //    .Select(st => new EmployeeStatutoryIdentityNo
                        //    {
                        //        Id = st.Id,
                        //        TDSRegime = st.TDSRegime,
                        //        EmployeePanno = st.EmployeePanno,
                        //    }).ToList()
                    },

                    //EmployeeCtcDetails = e.EmployeeCtcDetails
                    //    .Where(d => d.PayHead.PayHeadName.Contains("TDS") && d.Value > 0)
                    //    .Select(d => new EmployeeCtcDetail
                    //    {
                    //        EmployeeCtcDetailId = d.EmployeeCtcDetailId,
                    //        PayHeadId = d.PayHeadId,
                    //        PayHead = new PayHead
                    //        {
                    //            PayHeadName = d.PayHead.PayHeadName
                    //        },
                    //        Value = d.Value
                    //    }).ToList()
                })
                .ToListAsync();
            return result;
        }



        public async Task<List<PayHead>> GetAnnualPayHeadsAsync()
        {
            return await _SD_NemoDbContext.PayHeads
                .Include(ph => ph.PayHeadGroup)
                .Where(ph => ph.PayHeadGroup.PayHeadGroupName == "Annual" && ph.Status == 1)
                .ToListAsync();
        }


    }
}
