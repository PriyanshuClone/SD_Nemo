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





        //public List<EmployeeBasicDetail> TableReportList()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.EmployeeBasicDetails
        //        .Include(bd => bd.EmployeeBankDetails)
        //        .Include(C => C.EmployeeContactDetails)
        //        .Include(E => E.EmployeeEducationDetails)
        //        .Include(I => I.EmployeeIdentificationProofs)
        //          .Include(F => F.EmployeeFamilyDetails).ToList();
        //}     


        //public List<string> GetTableNames()
        //{
        //    var tableNames = _SD_NemoDbContext.Database.SqlQuery<string>("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_CATALOG = SD_Nemo_DB ").ToList();
        //    return tableNames;
        //}



        //public List<EmployeeBasicDetail> TableReportList(string tableName)
        //{
        //    // Use reflection to get the table dynamically based on the table name
        //    var result = _SD_NemoDbContext;
        //    var entityType = result.Model.GetEntityTypes().FirstOrDefault(t => t.GetTableName() == tableName);

        //    if (entityType == null)
        //    {
        //        throw new ArgumentException($"Table '{tableName}' does not exist in the database.");
        //    }

        //    var query = result.Set(entityType.ClrType).AsQueryable();

        //    return query.Cast<EmployeeBasicDetail>().ToList();
        //}





        public List<string> TableReportList()
        {
            var tableNames = _SD_NemoDbContext.Model.GetEntityTypes()
                .Select(t => t.GetTableName())
                .ToList();
            return tableNames;
        }

    }
}
