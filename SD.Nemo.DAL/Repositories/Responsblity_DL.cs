using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class Responsblity_DL : IResponsblity_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Responsblity_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<ResponsiblityMaster> CreateResponsblity(ResponsiblityMaster responsiblityMaster)
        {
            var result = await _SD_NemoDbContext.AddAsync(responsiblityMaster);
            _SD_NemoDbContext.SaveChanges();
            return responsiblityMaster;
        }

        public List<ResponsiblityMaster> ResponsblityList()
        {
            var result = _SD_NemoDbContext;
            return result.ResponsiblityMasters
                .ToList();
        }

        public async Task<ResponsiblityMaster> ResponsblityById(Guid ResponsiblityMasterID)
        {

            var bonus = await _SD_NemoDbContext.ResponsiblityMasters
                               .FirstOrDefaultAsync(x => x.ResponsiblityMasterID == ResponsiblityMasterID);
            return bonus;

        }
        public async Task<ResponsiblityMaster> ResponsblityUpdate(ResponsiblityMaster responsiblityMaster)
        {
            _SD_NemoDbContext.Entry(responsiblityMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return responsiblityMaster;
        }

        public async Task<bool> DeleteResponsblity(Guid ResponsiblityMasterID)
        {
            var bonusToDelet = await _SD_NemoDbContext.ResponsiblityMasters.FirstOrDefaultAsync(x => x.ResponsiblityMasterID == ResponsiblityMasterID);
            var result = _SD_NemoDbContext.ResponsiblityMasters.Remove(bonusToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        //................................x...................................................x................................................x...............................................x
        public async Task<ResponsiblityArchMapping> CreateResponsiblityArchMapping(ResponsiblityArchMapping responsiblityMaster)
        {
            var result = await _SD_NemoDbContext.AddAsync(responsiblityMaster);
            _SD_NemoDbContext.SaveChanges();
            return responsiblityMaster;
        }

        public List<ResponsiblityArchMapping> ResponsiblityArchMappingList()
        {
            var result = _SD_NemoDbContext.ResponsiblityArchMappings.Include(x => x.ResponsiblityMasters).ToList();

            var branches = _SD_NemoDbContext.CompanyBranches.Select(b => new { b.Id, b.CompanyBranchName }).ToList().ToDictionary(k => k.Id, v => v.CompanyBranchName);
            var departments = _SD_NemoDbContext.Departments.Select(d => new { d.DepartmentId, d.DepartmentName }).ToList().ToDictionary(k => k.DepartmentId, v => v.DepartmentName);
            var designations = _SD_NemoDbContext.Designations.Select(d => new { d.Id, d.DesignationName }).ToList().ToDictionary(k => k.Id, v => v.DesignationName);

            foreach (var item in result)
            {
                if (item.ResponsiblityMasters != null)
                {
                    item.ResponsibilityName = item.ResponsiblityMasters.ResponsiblityName;
                }

                if (item.BranchNames != null && item.BranchNames.Any())
                {
                    var names = new List<string>();
                    foreach (var idStr in item.BranchNames)
                    {
                        if (Guid.TryParse(idStr, out Guid guidId) && branches.ContainsKey(guidId))
                        {
                            names.Add(branches[guidId]);
                        }
                        else
                        {
                            names.Add(idStr);
                        }
                    }
                    item.BranchNamesStr = string.Join(", ", names);
                }

                if (item.DepartmentNames != null && item.DepartmentNames.Any())
                {
                    var names = new List<string>();
                    foreach (var idStr in item.DepartmentNames)
                    {
                        if (Guid.TryParse(idStr, out Guid guidId) && departments.ContainsKey(guidId))
                        {
                            names.Add(departments[guidId]);
                        }
                        else
                        {
                            names.Add(idStr);
                        }
                    }
                    item.DepartmentNamesStr = string.Join(", ", names);
                }

                if (item.DesignationNames != null && item.DesignationNames.Any())
                {
                    var names = new List<string>();
                    foreach (var idStr in item.DesignationNames)
                    {
                        if (Guid.TryParse(idStr, out Guid guidId) && designations.ContainsKey(guidId))
                        {
                            names.Add(designations[guidId]);
                        }
                        else
                        {
                            names.Add(idStr);
                        }
                    }
                    item.DesignationNamesStr = string.Join(", ", names);
                }
            }
            return result;
        }

        public async Task<ResponsiblityArchMapping> ResponsiblityArchMappingById(Guid ResponsiblityArchMappingID)
        {

            var bonus = await _SD_NemoDbContext.ResponsiblityArchMappings
                               .FirstOrDefaultAsync(x => x.ResponsiblityArchMappingID == ResponsiblityArchMappingID);
            return bonus;

        }
        public async Task<ResponsiblityArchMapping> ResponsiblityArchMappingUpdate(ResponsiblityArchMapping responsiblityMaster)
        {
            _SD_NemoDbContext.Entry(responsiblityMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return responsiblityMaster;
        }

        public async Task<bool> DeleteResponsiblityArchMapping(Guid ResponsiblityArchMappingID)
        {
            var ResponsiblityArchMappingToDelet = await _SD_NemoDbContext.ResponsiblityArchMappings.FirstOrDefaultAsync(x => x.ResponsiblityArchMappingID == ResponsiblityArchMappingID);
            var result = _SD_NemoDbContext.ResponsiblityArchMappings.Remove(ResponsiblityArchMappingToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //................................x...................................................x................................................x...............................................x
        public async Task<EmployeeResponsblityMapping> CreateEmployeeResponsblityMapping(EmployeeResponsblityMapping responsiblityMaster)
        {
            var result = await _SD_NemoDbContext.AddAsync(responsiblityMaster);
            _SD_NemoDbContext.SaveChanges();
            return responsiblityMaster;
        }

        public List<EmployeeResponsblityMapping> EmployeeResponsblityMappingList()
        {
            var query = from erm in _SD_NemoDbContext.EmployeeResponsblityMappings
                        join ram in _SD_NemoDbContext.ResponsiblityArchMappings on erm.ResponsiblityArchMappingId equals ram.ResponsiblityArchMappingID
                        join rm in _SD_NemoDbContext.ResponsiblityMasters on ram.ResponsiblityMasterID equals rm.ResponsiblityMasterID into rmGroup
                        from rm in rmGroup.DefaultIfEmpty()
                        join ecd in _SD_NemoDbContext.EmployeeContactDetails on erm.Email equals ecd.Email
                        join emp in _SD_NemoDbContext.EmployeeBasicDetails on ecd.EmployeeId equals emp.EmployeeId
                        join dept in _SD_NemoDbContext.Departments on emp.DepartmentId equals dept.DepartmentId into deptGroup
                        from dept in deptGroup.DefaultIfEmpty()
                        join desig in _SD_NemoDbContext.Designations on emp.DesignationId equals desig.Id into desigGroup
                        from desig in desigGroup.DefaultIfEmpty()
                        join br in _SD_NemoDbContext.CompanyBranches on emp.CompanyBranchId equals br.Id into brGroup
                        from br in brGroup.DefaultIfEmpty()
                        select new
                        {
                            Erm = erm,
                            RmName = rm != null ? rm.ResponsiblityName : null,
                            EmpName = emp.EmployeeFirstName + " " + (emp.EmployeeLastName ?? ""),
                            DeptName = dept != null ? dept.DepartmentName : null,
                            DesigName = desig != null ? desig.DesignationName : null,
                            BranchName = br != null ? br.CompanyBranchName : null
                        };

            var list = query.ToList();
            var result = new List<EmployeeResponsblityMapping>();
            foreach (var item in list)
            {
                var mapping = item.Erm;
                mapping.ResponsibilityName = item.RmName;
                mapping.EmployeeName = item.EmpName;
                mapping.DepartmentName = item.DeptName;
                mapping.DesignationName = item.DesigName;
                mapping.BranchName = item.BranchName;
                result.Add(mapping);
            }
            return result;
        }

        public async Task<EmployeeResponsblityMapping> EmployeeResponsblityMappingById(Guid EmployeeResponsblityMappingID)
        {

            var bonus = await _SD_NemoDbContext.EmployeeResponsblityMappings
                               .FirstOrDefaultAsync(x => x.EmployeeResponsblityMappingID == EmployeeResponsblityMappingID);
            return bonus;

        }
        public async Task<EmployeeResponsblityMapping> EmployeeResponsblityMappingUpdate(EmployeeResponsblityMapping responsiblityMaster)
        {
            _SD_NemoDbContext.Entry(responsiblityMaster).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return responsiblityMaster;
        }

        public async Task<bool> DeleteEmployeeResponsblityMapping(Guid EmployeeResponsblityMappingID)
        {
            var ResponsiblityArchMappingToDelet = await _SD_NemoDbContext.EmployeeResponsblityMappings.FirstOrDefaultAsync(x => x.EmployeeResponsblityMappingID == EmployeeResponsblityMappingID);
            var result = _SD_NemoDbContext.EmployeeResponsblityMappings.Remove(ResponsiblityArchMappingToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
