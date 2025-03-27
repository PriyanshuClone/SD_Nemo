using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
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
        private readonly ITenantDbContextFactory _dbContextFactory;
        public Perquisites_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<SD_Nemo_API.Data.PerquisitesHead> CreatePerquisitesHead(SD_Nemo_API.Data.PerquisitesHead perquisitesHead)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(perquisitesHead);
            await _SD_NemoDbContext.SaveChangesAsync();
            return perquisitesHead;
        }

        public List<SD_Nemo_API.Data.PerquisitesHead> PerquisitesHeadList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.PerquisitesHeads.ToList();
        }

        public async Task<SD_Nemo_API.Data.PerquisitesHead> PerquisitesHeadById(Guid GuidPerquisitesHeadId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.PerquisitesHeads.FindAsync(GuidPerquisitesHeadId);
            return result;
        }

        public async Task<SD_Nemo_API.Data.PerquisitesHead> PerquisitesHeadUpdate(SD_Nemo_API.Data.PerquisitesHead perquisitesHead)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(perquisitesHead).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return perquisitesHead;
        }

        public async Task<bool> DeletePerquisitesHead(Guid GuidPerquisitesHeadId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var PerquisitesHead = await _SD_NemoDbContext.PerquisitesHeads.FirstOrDefaultAsync(x => x.Id == GuidPerquisitesHeadId);
            var result = _SD_NemoDbContext.PerquisitesHeads.Remove(PerquisitesHead);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        // Employee Perquisite

        public async Task<EmployeePerquisite> CreateEmployeePerquisite(EmployeePerquisite employeePerquisite)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(employeePerquisite);
            await _SD_NemoDbContext.SaveChangesAsync();
            return employeePerquisite;
        }

        public List<EmployeePerquisite> EmployeePerquisiteList()
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.EmployeePerquisites.ToList();
        }

        public async Task<EmployeePerquisite> EmployeePerquisiteById(Guid GuidPerquisitesCalculationId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.EmployeePerquisites.FindAsync(GuidPerquisitesCalculationId);
            return result;
        }

        public async Task<EmployeePerquisite> EmployeePerquisiteUpdate(EmployeePerquisite employeePerquisite)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(employeePerquisite).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeePerquisite;
        }

        public async Task<bool> DeleteEmployeePerquisite(Guid GuidPerquisitesCalculationId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var employeePerquisite = await _SD_NemoDbContext.EmployeePerquisites.FirstOrDefaultAsync(x => x.Id == GuidPerquisitesCalculationId);
            var result = _SD_NemoDbContext.EmployeePerquisites.Remove(employeePerquisite);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }
    }
}
