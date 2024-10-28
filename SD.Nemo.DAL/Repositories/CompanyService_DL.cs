using Microsoft.AspNetCore.Identity;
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
    public class CompanyService_DL:ICompanyService_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public CompanyService_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<Company> CreateCompany(Company company)
        {
            try
            {
                var result = await _SD_NemoDbContext.AddAsync(company);
                _SD_NemoDbContext.SaveChanges();
                return company;
            }
            catch(Exception exp) 
            {
                throw exp;
            }
        }

        public List<Company> CompanyList()
        {
            var result = _SD_NemoDbContext;
            return result.Companies.Include(G => G.CompanyGroup)
                .ToList();
        }

        //public async Task<Company> CompanyById(Guid guidCompanyId)
        //{

        //    var companydto = await _SD_NemoDbContext.Companies.Include(G => G.CompanyGroup)
        //        .FirstOrDefaultAsync(x => x.Id == guidCompanyId);
        //    // .FindAsync(guidCompanyId);
        //    //if (companydto == null)
        //    //{
        //    //    return NotFound(companydto);
        //    //}
        //    return companydto;

        //}

        public async Task<Company> CompanyById(Guid guidCompanyId)
        {

            var companydto = await _SD_NemoDbContext.Companies.Include(C => C.CompanyGroup).FirstOrDefaultAsync(x => x.CompanyId == guidCompanyId);

            return companydto;

        }


        public async Task<Company> CompanyUpdate(Company company)
        {
            _SD_NemoDbContext.Entry(company).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            //_SD_NemoDbContext.SaveChanges();
            return company;
        }

        public async Task<bool> DeleteCompany(Guid guidCompanyId)
        {
            var CompanyToDelet = await _SD_NemoDbContext.Companies.FirstOrDefaultAsync(x => x.CompanyId == guidCompanyId);
            var result = _SD_NemoDbContext.Companies.Remove(CompanyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
