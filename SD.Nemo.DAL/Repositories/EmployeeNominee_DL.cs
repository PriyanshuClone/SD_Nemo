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
    public class EmployeeNominee_DL : IEmployeeNominee_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public EmployeeNominee_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<EmployeeNominee> CreateEmployeeNomineeCommon(EmployeeNominee employeeNominee)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeNominee);
            _SD_NemoDbContext.SaveChanges();
            return employeeNominee;
        }


    }
}
