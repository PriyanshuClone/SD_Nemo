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
    public class Report_DL : IReport_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public Report_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        public List<Department> DepartmentReportList()
        {
            var result = _SD_NemoDbContext;
            return result.Departments.ToList();
        }

        public List<Designation> DesignationReportList()
        {
            var result = _SD_NemoDbContext;
            return result.Designations.ToList();
        }


        public List<EmployeeBasicDetail> EmployeeReportList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeBasicDetails.ToList();
        }


       


        public List<EmployeeBasicDetail> TableReportList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeBasicDetails
                .Include(bd => bd.EmployeeBankDetails)
                .Include(C => C.EmployeeContactDetails)
                .Include(E => E.EmployeeEducationDetails)
                .Include(I => I.EmployeeIdentificationProofs)
                  .Include(F => F.EmployeeFamilyDetails).ToList();
        }     




    }
}
