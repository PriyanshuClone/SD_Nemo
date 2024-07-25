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
    public class Department_DL : IDepartment_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Department_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<Department> CreateDepartment(Department department)
        {
            var result = await _SD_NemoDbContext.AddAsync(department);
            _SD_NemoDbContext.SaveChanges();
            return department;
        }

        public List<Department> DepartmentList()
        {
            var result = _SD_NemoDbContext;
            return result.Departments.ToList();
        }

        public async Task<Department> DepartmentById(Guid guidDepartmentById)
        {

            var department = await _SD_NemoDbContext.Departments.FindAsync(guidDepartmentById);

            return department;

        }
        public async Task<Department> DepartmentUpdate(Department department)
        {
            _SD_NemoDbContext.Entry(department).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return department;
        }

        public async Task<bool> DeleteDepartment(Guid guidDepartmentById)
        {
            var DepartmentToDelet = await _SD_NemoDbContext.Departments.FirstOrDefaultAsync(x => x.DepartmentId == guidDepartmentById);
            var result = _SD_NemoDbContext.Departments.Remove(DepartmentToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



    }
}
