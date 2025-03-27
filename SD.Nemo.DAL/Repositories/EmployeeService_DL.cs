using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class EmployeeService_DL : IEmployeeService_DL
    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        public EmployeeService_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();

        //Employee common..............x....................x.....................x.................x......................................x.......................x.............x
        public async Task<EmployeeBasicDetail> CreateEmployeeCommon(EmployeeBasicDetail tblEmployeeBasicDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeBasicDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeBasicDetail;
        }
        //EmployeePersonal common..............x....................x.....................x.................x......................................x.......................x.............x

        public async Task<EmployeePersonalDetail> CreateEmployeeCommon(EmployeePersonalDetail tblEmployeePersonalDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeePersonalDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeePersonalDetail;
        }




        public List<EmployeePersonalDetail> EmployeeBasicDetailAndPersonalList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;

            return result.EmployeePersonalDetails.Include(E => E.EmployeeBasicDetail).ThenInclude(D=> D.Designation)
                .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Department)
                  .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.CompanyBranch)
                   .Include(E => E.EmployeeBasicDetail).ThenInclude(D => D.Company)
                  .AsNoTracking()

                .ToList();
        }



        //Employee..................x...................x.................x...........................x.............................x.....................x......................x

        public async Task<EmployeeBasicDetail> CreateEmployeeBasicDetail(EmployeeBasicDetail tblEmployeeBasicDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeBasicDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeBasicDetail;
        }

        public List<EmployeeBasicDetail> EmployeeBasicDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeBasicDetails.Include(D => D.Designation).Include(D => D.Department)
                .ToList();
        }

        public async Task<EmployeeBasicDetail> EmployeeBasicDetailById(Guid GuidEmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employee = await _SD_NemoDbContext.EmployeeBasicDetails.Include(C => C.Company).Include(Cb =>Cb.CompanyBranch).Include(Ds => Ds.Designation).Include(D => D.Department).Include(D => D.Manager)
                .FirstOrDefaultAsync(x => x.EmployeeId == GuidEmployeeId);           
            return employee;

        }
        public async Task<EmployeeBasicDetail> EmployeeBasicDetailUpdate(EmployeeBasicDetail tblEmployeeBasicDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(tblEmployeeBasicDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
          
            return tblEmployeeBasicDetail;
        }

        public async Task<EmployeePersonalDetail> EmployeeBasicDetailUpdate(EmployeePersonalDetail tblEmployeeBasicDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(tblEmployeeBasicDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeBasicDetail;
        }

        public async Task<bool> DeleteEmployeeBasicDetail(Guid GuidEmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeToDelet = await _SD_NemoDbContext.EmployeeBasicDetails.FirstOrDefaultAsync(x => x.EmployeeId == GuidEmployeeId);
            var result = _SD_NemoDbContext.EmployeeBasicDetails.Remove(EmployeeToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //// Employe Contact Detail.................x......x...........x..............x......x.........x..

        public async Task<EmployeeContactDetail> CreateEmployeeContactDetail(EmployeeContactDetail tblEmployeeContactDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeContactDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeContactDetail;
        }

        public List<EmployeeContactDetail> EmployeeContactDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeContactDetails.ToList();
        }

        public List<EmployeeContactDetail> EmployeeContactDetailListByEmployeeId(Guid EmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeContactDetail = _SD_NemoDbContext.EmployeeContactDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return EmployeeContactDetail;
        }



        public async Task<EmployeeContactDetail> EmployeeContactDetailById(Guid GuidEmployeeContactDetailsId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employee = await _SD_NemoDbContext.EmployeeContactDetails.FindAsync(GuidEmployeeContactDetailsId);

            return employee;

        }
        public async Task<EmployeeContactDetail> EmployeeContactDetailUpdate(EmployeeContactDetail tblEmployeeContactDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(tblEmployeeContactDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeContactDetail;
        }

        public async Task<bool> DeleteEmployeeContactDetail(Guid GuidEmployeeContactDetailsId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeToDelet = await _SD_NemoDbContext.EmployeeContactDetails.FirstOrDefaultAsync(x => x.EmployeeContactDetailsId == GuidEmployeeContactDetailsId);
            var result = _SD_NemoDbContext.EmployeeContactDetails.Remove(EmployeeToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //// Employe family Contact Detail.................x......x...........x..............x......x.........x..

        public async Task<EmployeeContactDetailsFamily> CreateEmployeeFamilyContactDetail(EmployeeContactDetailsFamily tblEmployeeContactDetailsFamily)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeContactDetailsFamily);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeContactDetailsFamily;
        }

        public List<EmployeeContactDetailsFamily> EmployeeFamilyContactDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeFamilyContactDetails.ToList();
        }


        public List<EmployeeContactDetailsFamily> EmployeeFamilyConatctDetailListbyEmployeeFamilyId(Guid EmployeeFamilyId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeFamilyDetail = _SD_NemoDbContext.EmployeeFamilyContactDetails.Where(x => x.EmployeeFamilyId == EmployeeFamilyId).ToList();
            return employeeFamilyDetail;
        }


        public async Task<EmployeeContactDetailsFamily> EmployeeFamilyContactDetailById(Guid GuidEmployeeContactDetailsFamilyId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeFamily = await _SD_NemoDbContext.EmployeeFamilyContactDetails.FindAsync(GuidEmployeeContactDetailsFamilyId);

            return employeeFamily;

        }
        public async Task<EmployeeContactDetailsFamily> EmployeeFamilyContactDetailUpdate(EmployeeContactDetailsFamily tblEmployeeContactDetailsFamily)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(tblEmployeeContactDetailsFamily).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeContactDetailsFamily;
        }

        public async Task<bool> DeleteEmployeeFamilyContactDetail(Guid GuidEmployeeContactDetailsFamilyId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeFamilyToDelet = await _SD_NemoDbContext.EmployeeFamilyContactDetails.FirstOrDefaultAsync(x => x.Id == GuidEmployeeContactDetailsFamilyId);
            var result = _SD_NemoDbContext.EmployeeFamilyContactDetails.Remove(EmployeeFamilyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<object>> GetFamilyDetailsAsync(Guid employeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.EmployeeFamilyDetails
                .Where(f => f.EmployeeId == employeeId)
                .Select(f => new
                {
                    f.EmployeeFamilyId,
                    f.MemberName,
                    f.MemberRelation,
                    f.MemberDob,
                    f.EmployeeId,
                    f.Status,
                    ContactDetails = _SD_NemoDbContext.EmployeeFamilyContactDetails
                        .Where(c => c.EmployeeFamilyId == f.EmployeeFamilyId && c.Status == 1)
                        .Select(c => new
                        {
                            c.Id,
                            c.WorkEmailId,
                            c.PersonalEmailId,
                            c.PrimaryMobileNo,
                            c.SecondaryMobileNo,
                            c.WorkPhoneNo,
                            c.EmergencyContactNumber,
                            c.Remark,
                            c.Status
                        }).ToList()
                })
                .ToListAsync();

            return result.Cast<object>().ToList(); // Convert to object list for generic return
        }


        //// Employe Bank Contact Detail.................x......x...........x..............x......x.........x..



        public async Task<EmployeeBankDetail> CreateEmployeeBankDetail(EmployeeBankDetail tblEmployeeBankDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeBankDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeBankDetail;
        }

        public List<EmployeeBankDetail> EmployeeBankDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeBankDetails.ToList();
        }

        public List<EmployeeBankDetail> EmployeeBankDetailListByEmployeeId(Guid EmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeBankDetail = _SD_NemoDbContext.EmployeeBankDetails.Include(B =>B.BankMaster)
                .Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeeBankDetail;
        }

        public async Task<EmployeeBankDetail> EmployeeBankDetailById(Guid GuidEmployeeBankDetailsId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeBankDetail = await _SD_NemoDbContext.EmployeeBankDetails.FindAsync(GuidEmployeeBankDetailsId);

            return employeeBankDetail;

        }
        public async Task<EmployeeBankDetail> EmployeeBankDetailUpdate(EmployeeBankDetail tblEmployeeBankDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(tblEmployeeBankDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeBankDetail;
        }

        public async Task<bool> DeleteEmployeeBankDetail(Guid GuidEmployeeBankDetailsId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeBankToDelet = await _SD_NemoDbContext.EmployeeBankDetails.FirstOrDefaultAsync(x => x.Id == GuidEmployeeBankDetailsId);
            var result = _SD_NemoDbContext.EmployeeBankDetails.Remove(EmployeeBankToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //// Employe family  Detail.................x......x...........x..............x......x.........x..

        public async Task<EmployeeFamilyDetail> CreateEmployeeFamilyDetail(EmployeeFamilyDetail employeeFamilyDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeFamilyDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeeFamilyDetail;
        }

        public List<EmployeeFamilyDetail> EmployeeFamilyDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeFamilyDetails.ToList();
        }

        public List<EmployeeFamilyDetail> EmployeeFamilyDetailListbyEmployeeId(Guid EmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeFamilyDetail = _SD_NemoDbContext.EmployeeFamilyDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeeFamilyDetail;
        }


        public async Task<EmployeeFamilyDetail> EmployeeFamilyDetailById(Guid Id)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeFamilyDetail = await _SD_NemoDbContext.EmployeeFamilyDetails.FindAsync(Id);

            return employeeFamilyDetail;

        }
        public async Task<EmployeeFamilyDetail> EmployeeFamilyDetailUpdate(EmployeeFamilyDetail employeeFamilyDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeFamilyDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeFamilyDetail;
        }

        public async Task<bool> DeleteEmployeeFamilyDetail(Guid Id)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeFamilyToDelet = await _SD_NemoDbContext.EmployeeFamilyDetails.FirstOrDefaultAsync(x => x.EmployeeFamilyId == Id);
            var result = _SD_NemoDbContext.EmployeeFamilyDetails.Remove(EmployeeFamilyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //// Employe Education  Detail.................x......x...........x..............x......x.........x..

        public async Task<EmployeeEducationDetail> CreateEmployeeEducationDetail(EmployeeEducationDetail employeeEducationDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeEducationDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeeEducationDetail;
        }

        public List<EmployeeEducationDetail> EmployeeEducationDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeEducationDetails.ToList();
        }

        public List<EmployeeEducationDetail> EmployeeEductionDetailListbyEmployeeId(Guid EmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeEducationDetail = _SD_NemoDbContext.EmployeeEducationDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeeEducationDetail;
        }


        public async Task<EmployeeEducationDetail> EmployeeEducationDetailById(Guid Id)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeEducationDetail = await _SD_NemoDbContext.EmployeeEducationDetails.FindAsync(Id);

            return employeeEducationDetail;

        }
        public async Task<EmployeeEducationDetail> EmployeeEducationDetailUpdate(EmployeeEducationDetail employeeEducationDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeEducationDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeEducationDetail;
        }

        public async Task<bool> DeleteEmployeeEducationDetail(Guid Id)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeEduactionToDelet = await _SD_NemoDbContext.EmployeeEducationDetails.FirstOrDefaultAsync(x => x.EmployeeEducationDetailsId == Id);
            var result = _SD_NemoDbContext.EmployeeEducationDetails.Remove(EmployeeEduactionToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //// Employe Personal  Detail.................x......x...........x..............x......x.........x..

        public async Task<EmployeePersonalDetail> CreateEmployeePersonalDetail(EmployeePersonalDetail employeePersonalDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeePersonalDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeePersonalDetail;
        }

        public List<EmployeePersonalDetail> EmployeePersonalDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeePersonalDetails.ToList();
        }

        public List<EmployeePersonalDetail> EmployeePersonalDetailFieldDtoListbyEmployeeId(Guid EmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            //var employeePersonalDetail = _SD_NemoDbContext.EmployeePersonalDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            var employeePersonalDetail = _SD_NemoDbContext.EmployeePersonalDetails.Include(E => E.EmployeeBasicDetail).Where(x => x.EmployeeId == EmployeeId).ToList();
            //return result.Esirules.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).ToList();

            //var esiruledto = await _SD_NemoDbContext.Esirules.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).FirstOrDefaultAsync(x => x.Id == GuidEsiruleById);

            return employeePersonalDetail;
        }


        public async Task<EmployeePersonalDetail> EmployeePersonalDetailById(Guid Id)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeePersonalDetail = await _SD_NemoDbContext.EmployeePersonalDetails.FindAsync(Id);

            return employeePersonalDetail;

        }
        public async Task<EmployeePersonalDetail> EmployeePersonalDetailUpdate(EmployeePersonalDetail employeePersonalDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeePersonalDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeePersonalDetail;
        }

        public async Task<bool> DeleteEmployeePersonalDetail(Guid Id)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeePersonalToDelet = await _SD_NemoDbContext.EmployeePersonalDetails.FirstOrDefaultAsync(x => x.EmployeePersonalDetailsId == Id);
            var result = _SD_NemoDbContext.EmployeePersonalDetails.Remove(EmployeePersonalToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //// Employe Identification  Detail.................x......x...........x..............x......x.........x..

        public async Task<EmployeeIdentificationProof> CreateEmployeeIdentificationDetail(EmployeeIdentificationProof employeeIdentificationProof)
        {
            using var _SD_NemoDbContext = GetDbContext();
            employeeIdentificationProof.EmployeeIdentificationNo = EncryptDecryptManager.Encrypt(employeeIdentificationProof.EmployeeIdentificationNo);
            var result = await _SD_NemoDbContext.AddAsync(employeeIdentificationProof);
            _SD_NemoDbContext.SaveChanges();
            return employeeIdentificationProof;
        }

        public List<EmployeeIdentificationProof> EmployeeIdentificationDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext.EmployeeIdentificationProofs.ToList();
            foreach (var item in result)
            {
                item.EmployeeIdentificationNo = EncryptDecryptManager.Decrypt(item.EmployeeIdentificationNo);
            }
            return result;
        }

        public List<EmployeeIdentificationProof> EmployeeIdentificationDetailListbyEmployeeId(Guid EmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeIdentificationDetail = _SD_NemoDbContext.EmployeeIdentificationProofs.Where(x => x.EmployeeId == EmployeeId).ToList();
            foreach(var item in employeeIdentificationDetail)
            {
                item.EmployeeIdentificationNo = EncryptDecryptManager.Decrypt(item.EmployeeIdentificationNo);
            }
            return employeeIdentificationDetail;
        }


        public async Task<EmployeeIdentificationProof> EmployeeIdentificationDetailById(Guid Id)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeIdentificationDetail = await _SD_NemoDbContext.EmployeeIdentificationProofs.FindAsync(Id);
            employeeIdentificationDetail.EmployeeIdentificationNo = EncryptDecryptManager.Decrypt(employeeIdentificationDetail.EmployeeIdentificationNo);
            return employeeIdentificationDetail;

        }
        public async Task<EmployeeIdentificationProof> EmployeeIdentificationDetailUpdate(EmployeeIdentificationProof employeeIdentificationProof)
        {
            using var _SD_NemoDbContext = GetDbContext();
            employeeIdentificationProof.EmployeeIdentificationNo = EncryptDecryptManager.Encrypt(employeeIdentificationProof.EmployeeIdentificationNo);
            _SD_NemoDbContext.Entry(employeeIdentificationProof).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeIdentificationProof;
        }

        public async Task<bool> DeleteEmployeeIdentificationDetail(Guid Id)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeIdentificationToDelet = await _SD_NemoDbContext.EmployeeIdentificationProofs.FirstOrDefaultAsync(x => x.EmployeeIdentificationProofId == Id);
            var result = _SD_NemoDbContext.EmployeeIdentificationProofs.Remove(EmployeeIdentificationToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //// Employe StatutoryIdentity  Detail.................x......x...........x..............x......x.........x..

        public async Task<EmployeeStatutoryIdentityNo> CreateEmployeeStatutoryIdentityNo(EmployeeStatutoryIdentityNo employeeStatutoryIdentityNo)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeStatutoryIdentityNo);
            _SD_NemoDbContext.SaveChanges();
            return employeeStatutoryIdentityNo;
        }

        public List<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeStatutoryIdentityNos.ToList();
        }

        public List<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityListbyEmployeeId(Guid EmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeStatutoryIdentityNo = _SD_NemoDbContext.EmployeeStatutoryIdentityNos.Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeeStatutoryIdentityNo;
        }


        public async Task<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityById(Guid Id)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeStatutoryIdentityNo = await _SD_NemoDbContext.EmployeeStatutoryIdentityNos.FindAsync(Id);

            return employeeStatutoryIdentityNo;

        }
        public async Task<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityUpdate(EmployeeStatutoryIdentityNo employeeStatutoryIdentityNo)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeeStatutoryIdentityNo).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeStatutoryIdentityNo;
        }

        public async Task<bool> DeleteEmployeeStatutoryIdentity(Guid Id)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeStatutoryIdentityToDelet = await _SD_NemoDbContext.EmployeeStatutoryIdentityNos.FirstOrDefaultAsync(x => x.Id == Id);
            var result = _SD_NemoDbContext.EmployeeStatutoryIdentityNos.Remove(EmployeeStatutoryIdentityToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //// Employe family Identification Detail.................x......x...........x..............x......x.........x..

        public async Task<EmployeeFamilyIdentificationProof> CreateEmployeeFamilyIdentification(EmployeeFamilyIdentificationProof employeeFamilyIdentificationProof)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeeFamilyIdentificationProof);
            _SD_NemoDbContext.SaveChanges();
            return employeeFamilyIdentificationProof;
        }

        public List<EmployeeFamilyIdentificationProof> EmployeeFamilyIdenficationList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeeFamilyIdentificationProofs.ToList();
        }

        public List<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationListbyEmployeeFamilyId(Guid EmployeeFamilyId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeFamilyIdentificationDetail = _SD_NemoDbContext.EmployeeFamilyIdentificationProofs.Where(x => x.EmployeeFamilyId == EmployeeFamilyId).ToList();
            return employeeFamilyIdentificationDetail;
        }

        public async Task<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationById(Guid EmployeeFamilyIdentificationProofId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeeFamilyIdentification = await _SD_NemoDbContext.EmployeeFamilyIdentificationProofs.FindAsync(EmployeeFamilyIdentificationProofId);

            return employeeFamilyIdentification;

        }
        public async Task<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationUpdate(EmployeeFamilyIdentificationProof tblEmployeeFamilyIdentificationProof)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(tblEmployeeFamilyIdentificationProof).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeFamilyIdentificationProof;
        }

        public async Task<bool> DeleteEmployeeFamilyIdentification(Guid EmployeeFamilyIdentificationProofId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeeFamilyToDelet = await _SD_NemoDbContext.EmployeeFamilyIdentificationProofs.FirstOrDefaultAsync(x => x.EmployeeFamilyIdentificationProofId == EmployeeFamilyIdentificationProofId);
            var result = _SD_NemoDbContext.EmployeeFamilyIdentificationProofs.Remove(EmployeeFamilyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        ///PfPreviousEmployeeDetail.............................................x.............................x..................................x..................................x

        public async Task<PfPreviousEmployeeDetail> CreatePfPreviousEmployeeDetail(PfPreviousEmployeeDetail pfPreviousEmployeeDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(pfPreviousEmployeeDetail);
            _SD_NemoDbContext.SaveChanges();
            return pfPreviousEmployeeDetail;
        }

        public List<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.PfPreviousEmployeeDetails.ToList();
        }


        public List<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailListByEmployeeId(Guid EmployeeId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var PfpreiviousEmployeeDetail = _SD_NemoDbContext.PfPreviousEmployeeDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return PfpreiviousEmployeeDetail;
        }


        public async Task<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailById(Guid PfPreviousEmployeeDetailId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var pfpreiviousEmployeeDetail = await _SD_NemoDbContext.PfPreviousEmployeeDetails.FindAsync(PfPreviousEmployeeDetailId);

            return pfpreiviousEmployeeDetail;

        }
        public async Task<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailUpdate(PfPreviousEmployeeDetail pfPreviousEmployeeDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(pfPreviousEmployeeDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return pfPreviousEmployeeDetail;
        }

        public async Task<bool> DeletePfPreviousEmployeeDetail(Guid PfPreviousEmployeeDetailId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var EmployeePreviusDetailToDelet = await _SD_NemoDbContext.PfPreviousEmployeeDetails.FirstOrDefaultAsync(x => x.PfPreviousEmployeeDetailId == PfPreviousEmployeeDetailId);
            var result = _SD_NemoDbContext.PfPreviousEmployeeDetails.Remove(EmployeePreviusDetailToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }









    }

}
