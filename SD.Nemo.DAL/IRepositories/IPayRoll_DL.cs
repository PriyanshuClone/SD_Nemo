using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IPayRoll_DL
    {
        // EmployeeEsiDetail

        Task<EmployeeEsiDetail> CreateEmployeeEsiDetail(EmployeeEsiDetail employeeEsiDetail);

        List<EmployeeEsiDetail> EmployeeEsiDetailsList();

        Task<EmployeeEsiDetail> EmployeeEsiDetailsById(Guid GuidEmployeeEsiDetailsId);

        Task<EmployeeEsiDetail> EmployeeEsiDetailUpdate(EmployeeEsiDetail employeeEsiDetail);

        Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailsId);


        //EmployeeCtc
        Task<EmployeeCtc> CreateEmployeeCtc(EmployeeCtc employeeCtc);

        List<EmployeeCtc> EmployeeCtcList();

        Task<EmployeeCtc> EmployeeCtcById(Guid GuidEmployeeCtcId);

        Task<EmployeeCtc> EmployeeCtcUpdate(EmployeeCtc employeeCtc);

        Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeCtcId);


        // EmployeeCtcDetail

        Task<EmployeeCtcDetail> CreateEmployeeCtcDetail(EmployeeCtcDetail employeeCtcDetail);

        List<EmployeeCtcDetail> EmployeeCtcDetailList();

        Task<EmployeeCtcDetail> EmployeeCtcDetailById(Guid GuidEmployeeId);

        Task<EmployeeCtcDetail> EmployeeCtcDetailUpdate(EmployeeCtcDetail employeeCtcDetail);

        Task<bool> DeleteEmployeeCtcDetail(Guid EmployeeId);

        
        // Employee Allowed Leaves

        Task<EmployeeAllowedLeaves> CreateEmployeeAllowedLeaves(EmployeeAllowedLeaves employeeAllowedLeaves);

        List<EmployeeAllowedLeaves> EmployeeAllowedLeavesList();

        Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesById(Guid employeeAllowedLeavesId);

        Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesUpdate(EmployeeAllowedLeaves employeeAllowedLeaves);

        Task<bool> DeleteEmployeeAllowedLeaves(Guid employeeAllowedLeavesId);


        // Employee Leaves Taken

        Task<EmployeeLeavesTaken> CreateEmployeeLeavesTaken(EmployeeLeavesTaken employeeLeavesTaken);

        List<EmployeeLeavesTaken> EmployeeLeavesTakenList();

        Task<EmployeeLeavesTaken> EmployeeLeavesTakenById(Guid employeeLeavesTakenId);

        Task<EmployeeLeavesTaken> EmployeeLeavesTakenUpdate(EmployeeLeavesTaken employeeLeavesTaken);

        Task<bool> DeleteEmployeeLeavesTaken(Guid employeeLeavesTakenId);
    }
}
