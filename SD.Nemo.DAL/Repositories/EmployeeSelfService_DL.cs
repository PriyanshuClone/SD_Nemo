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
    public class EmployeeSelfService_DL : IEmployeeSelfService_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;

        public EmployeeSelfService_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;   

        }


       

        public async Task<EmployeeBasicDetail> GetEmployeeById(Guid employeeId)
        {
            var data = await _SD_NemoDbContext.EmployeeBasicDetails
                .Include(e => e.EmployeeContactDetails)
               .Include(e => e.AddressDetailes)
               .ThenInclude(a => a.City)   // Include City
        .Include(e => e.AddressDetailes)
            .ThenInclude(a => a.State)  // Include State
        .Include(e => e.AddressDetailes)
            .ThenInclude(a => a.Country)
               .Include(e => e.EmployeeFamilyDetails).ThenInclude(d => d.EmployeeContactDetailsFamilies) 
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
            return data;
        }




    }
}
