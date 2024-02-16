using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
//using SD.Nemo.DAL.Migrations;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Perquisites_DL : IPerquisites_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Perquisites_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<SD_Nemo_API.Data.PerquisitesHead> CreatePerquisitesHead(SD_Nemo_API.Data.PerquisitesHead perquisitesHead)
        {
            var result = await _SD_NemoDbContext.AddAsync(perquisitesHead);
            await _SD_NemoDbContext.SaveChangesAsync();
            return perquisitesHead;
        }

        public List<SD_Nemo_API.Data.PerquisitesHead> PerquisitesHeadList()
        {
            var result = _SD_NemoDbContext;
            return result.PerquisitesHeads.ToList();
        }

        public async Task<SD_Nemo_API.Data.PerquisitesHead> PerquisitesHeadById(Guid GuidPerquisitesHeadId)
        {
            var result = await _SD_NemoDbContext.PerquisitesHeads.FindAsync(GuidPerquisitesHeadId);
            return result;
        }

        public async Task<SD_Nemo_API.Data.PerquisitesHead> PerquisitesHeadUpdate(SD_Nemo_API.Data.PerquisitesHead perquisitesHead)
        {
            _SD_NemoDbContext.Entry(perquisitesHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return perquisitesHead;
        }

        public async Task<bool> DeletePerquisitesHead(Guid GuidPerquisitesHeadId)
        {
            var PerquisitesHead = await _SD_NemoDbContext.PerquisitesHeads.FirstOrDefaultAsync(x => x.GuidPerquisitesHeadId == GuidPerquisitesHeadId);
            var result = _SD_NemoDbContext.PerquisitesHeads.Remove(PerquisitesHead);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        // Employee Perquisite

        public async Task<EmployeePerquisite> CreateEmployeePerquisite(EmployeePerquisite employeePerquisite)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeePerquisite);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeePerquisite;
        }

        public List<EmployeePerquisite> EmployeePerquisiteList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeePerquisites.ToList();
        }

        public async Task<EmployeePerquisite> EmployeePerquisiteById(Guid GuidPerquisitesCalculationId)
        {
            var result = await _SD_NemoDbContext.EmployeePerquisites.FindAsync(GuidPerquisitesCalculationId);
            return result;
        }

        public async Task<EmployeePerquisite> EmployeePerquisiteUpdate(EmployeePerquisite employeePerquisite)
        {
            _SD_NemoDbContext.Entry(employeePerquisite).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeePerquisite;
        }

        public async Task<bool> DeleteEmployeePerquisite(Guid GuidPerquisitesCalculationId)
        {
            var employeePerquisite = await _SD_NemoDbContext.EmployeePerquisites.FirstOrDefaultAsync(x => x.GuidPerquisitesCalculationId == GuidPerquisitesCalculationId);
            var result = _SD_NemoDbContext.EmployeePerquisites.Remove(employeePerquisite);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
