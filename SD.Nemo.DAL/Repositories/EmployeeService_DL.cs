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
    public class EmployeeService_DL : IEmployeeService_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public EmployeeService_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }


        public async Task<EmployeeBasicDetail> CreateEmployeeBasicDetail(EmployeeBasicDetail tblEmployeeBasicDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeBasicDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeBasicDetail;
        }

        public List<EmployeeBasicDetail> EmployeeBasicDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.TblEmployeeBasicDetailes.ToList();
        }

        public async Task<EmployeeBasicDetail> EmployeeBasicDetailById(Guid GuidEmployeeId)
        {

            var employee = await _SD_NemoDbContext.TblEmployeeBasicDetailes.FindAsync(GuidEmployeeId);
           
            return employee;

        }
        public async Task<EmployeeBasicDetail> EmployeeBasicDetailUpdate(EmployeeBasicDetail tblEmployeeBasicDetail)
        {
            _SD_NemoDbContext.Entry(tblEmployeeBasicDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
          
            return tblEmployeeBasicDetail;
        }

        public async Task<bool> DeleteEmployeeBasicDetail(Guid GuidEmployeeId)
        {
            var EmployeeToDelet = await _SD_NemoDbContext.TblEmployeeBasicDetailes.FirstOrDefaultAsync(x => x.Id == GuidEmployeeId);
            var result = _SD_NemoDbContext.TblEmployeeBasicDetailes.Remove(EmployeeToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //// Employe Contact Detail.................x......x...........x..............x......x.........x..


        public async Task<EmployeeContactDetail> CreateEmployeeContactDetail(EmployeeContactDetail tblEmployeeContactDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeContactDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeContactDetail;
        }

        public List<EmployeeContactDetail> EmployeeContactDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.TblEmployeeContactDetailes.ToList();
        }

        public async Task<EmployeeContactDetail> EmployeeContactDetailById(Guid GuidEmployeeContactDetailsId)
        {

            var employee = await _SD_NemoDbContext.TblEmployeeContactDetailes.FindAsync(GuidEmployeeContactDetailsId);

            return employee;

        }
        public async Task<EmployeeContactDetail> EmployeeContactDetailUpdate(EmployeeContactDetail tblEmployeeContactDetail)
        {
            _SD_NemoDbContext.Entry(tblEmployeeContactDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeContactDetail;
        }

        public async Task<bool> DeleteEmployeeContactDetail(Guid GuidEmployeeContactDetailsId)
        {
            var EmployeeToDelet = await _SD_NemoDbContext.TblEmployeeContactDetailes.FirstOrDefaultAsync(x => x.Id == GuidEmployeeContactDetailsId);
            var result = _SD_NemoDbContext.TblEmployeeContactDetailes.Remove(EmployeeToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //// Employe family Contact Detail.................x......x...........x..............x......x.........x..


        public async Task<EmployeeContactDetailsFamily> CreateEmployeeFamilyDetail(EmployeeContactDetailsFamily tblEmployeeContactDetailsFamily)
        {
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeContactDetailsFamily);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeContactDetailsFamily;
        }

        public List<EmployeeContactDetailsFamily> EmployeeFamilyDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeFamilyDetailes.ToList();
        }

        public async Task<EmployeeContactDetailsFamily> EmployeeFamilyDetailById(Guid GuidEmployeeContactDetailsFamilyId)
        {

            var employeeFamily = await _SD_NemoDbContext.EmployeeFamilyDetailes.FindAsync(GuidEmployeeContactDetailsFamilyId);

            return employeeFamily;

        }
        public async Task<EmployeeContactDetailsFamily> EmployeeFamilyDetailUpdate(EmployeeContactDetailsFamily tblEmployeeContactDetailsFamily)
        {
            _SD_NemoDbContext.Entry(tblEmployeeContactDetailsFamily).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeContactDetailsFamily;
        }

        public async Task<bool> DeleteEmployeeFamilyDetail(Guid GuidEmployeeContactDetailsFamilyId)
        {
            var EmployeeFamilyToDelet = await _SD_NemoDbContext.EmployeeFamilyDetailes.FirstOrDefaultAsync(x => x.Id == GuidEmployeeContactDetailsFamilyId);
            var result = _SD_NemoDbContext.EmployeeFamilyDetailes.Remove(EmployeeFamilyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //// Employe Bank Contact Detail.................x......x...........x..............x......x.........x..



        public async Task<EmployeeBankDetail> CreateEmployeeBankDetail(EmployeeBankDetail tblEmployeeBankDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeBankDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeBankDetail;
        }

        public List<EmployeeBankDetail> EmployeeBankDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeBankDetailes.ToList();
        }

        public async Task<EmployeeBankDetail> EmployeeBankDetailById(Guid GuidEmployeeBankDetailsId)
        {

            var employeeBankDetail = await _SD_NemoDbContext.EmployeeBankDetailes.FindAsync(GuidEmployeeBankDetailsId);

            return employeeBankDetail;

        }
        public async Task<EmployeeBankDetail> EmployeeBankDetailUpdate(EmployeeBankDetail tblEmployeeBankDetail)
        {
            _SD_NemoDbContext.Entry(tblEmployeeBankDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeBankDetail;
        }

        public async Task<bool> DeleteEmployeeBankDetail(Guid GuidEmployeeBankDetailsId)
        {
            var EmployeeBankToDelet = await _SD_NemoDbContext.EmployeeBankDetailes.FirstOrDefaultAsync(x => x.Id == GuidEmployeeBankDetailsId);
            var result = _SD_NemoDbContext.EmployeeBankDetailes.Remove(EmployeeBankToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //// Employe family  Detail.................x......x...........x..............x......x.........x..



        public async Task<EmployeeFamilyDetail> CreateEmployeeFamily(EmployeeFamilyDetail employeeFamilyDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeFamilyDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeeFamilyDetail;
        }

        public List<EmployeeFamilyDetail> EmployeeFamilyList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeFamilys.ToList();
        }

        public async Task<EmployeeFamilyDetail> EmployeeFamilyById(Guid Id)
        {

            var employeeFamilyDetail = await _SD_NemoDbContext.EmployeeFamilys.FindAsync(Id);

            return employeeFamilyDetail;

        }
        public async Task<EmployeeFamilyDetail> EmployeeFamilyUpdate(EmployeeFamilyDetail employeeFamilyDetail)
        {
            _SD_NemoDbContext.Entry(employeeFamilyDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeFamilyDetail;
        }

        public async Task<bool> DeleteEmployeeFamily(Guid Id)
        {
            var EmployeeFamilyToDelet = await _SD_NemoDbContext.EmployeeFamilys.FirstOrDefaultAsync(x => x.Id == Id);
            var result = _SD_NemoDbContext.EmployeeFamilys.Remove(EmployeeFamilyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }

}
