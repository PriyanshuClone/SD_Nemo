using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<Department_DL> _logger;
        public Department_DL(SD_NemoDbContext SD_NemoDbContext , ILogger<Department_DL> logger)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
            _logger = logger;

        }
        public async Task<Department> CreateDepartment(Department department)
        {
            _logger.LogInformation("CreateDepartment  in DAL start here..");
            var result = await _SD_NemoDbContext.AddAsync(department);
            _SD_NemoDbContext.SaveChanges();
            _logger.LogInformation("CreateDepartment  in DAL end here..");

            return department;
        }

        public List<Department> DepartmentList()
        {
            _logger.LogInformation("DepartmentList  in DAL start here..");

            var result = _SD_NemoDbContext;

            _logger.LogInformation("DepartmentList  in DAL end here..");

            return result.Departments.ToList();

        }

        public async Task<Department> DepartmentById(Guid guidDepartmentById)
        {

            _logger.LogInformation("DepartmentById  in DAL start here..");
            var department = await _SD_NemoDbContext.Departments.FindAsync(guidDepartmentById);

            _logger.LogInformation("DepartmentById  in DAL end here..");

            return department;

        }
        public async Task<Department> DepartmentUpdate(Department department)
        {
            _logger.LogInformation("DepartmentUpdate  in DAL start here..");

            _SD_NemoDbContext.Entry(department).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DepartmentUpdate  in DAL end here..");

            return department;
        }

        public async Task<bool> DeleteDepartment(Guid guidDepartmentById)
        {
            _logger.LogInformation("DeleteDepartment  in DAL start here..");

            var DepartmentToDelet = await _SD_NemoDbContext.Departments.FirstOrDefaultAsync(x => x.DepartmentId == guidDepartmentById);
            var result = _SD_NemoDbContext.Departments.Remove(DepartmentToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();

            _logger.LogInformation("DeleteDepartment  in DAL end here..");

            return true;
        }



    }
}
