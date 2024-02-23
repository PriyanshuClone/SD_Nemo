using SD.Nemo.BAL.DtoModels;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IPerquisites_DL
    {
        //  Perquisites Head
        Task<PerquisitesHead> CreatePerquisitesHead(PerquisitesHead perquisitesHead);

        List<PerquisitesHead> PerquisitesHeadList();

        Task<PerquisitesHead> PerquisitesHeadById(Guid GuidPerquisitesHeadId);

        Task<PerquisitesHead> PerquisitesHeadUpdate(PerquisitesHead perquisitesHead);

        Task<bool> DeletePerquisitesHead(Guid GuidPerquisitesHeadId);

        // Employee Perquisite

        Task<EmployeePerquisite> CreateEmployeePerquisite(EmployeePerquisite employeePerquisite);

        List<EmployeePerquisite> EmployeePerquisiteList();

        Task<EmployeePerquisite> EmployeePerquisiteById(Guid GuidPerquisitesCalculationId);

        Task<EmployeePerquisite> EmployeePerquisiteUpdate(EmployeePerquisite employeePerquisite);

        Task<bool> DeleteEmployeePerquisite(Guid GuidPerquisitesCalculationId);
    }
}
