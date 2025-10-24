using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IEmployeevpfandpfDetail_DL
    {
        Task<EmployeeVpfDetail> CreateEmployeeVpfDetail(EmployeeVpfDetail employeeVpfDetail);
        List<EmployeeVpfDetail> EmployeeVpfDetailList();

        List<EmployeeVpfDetail> EmployeeVpfDetailListbyEmployeeId(Guid EmployeeId);


        Task<EmployeeVpfDetail> EmployeeVpfDetailById(Guid guidEmployeeVpfDetailId);

        Task<EmployeeVpfDetail> EmployeeVpfDetailUpdate(EmployeeVpfDetail employeeVpfDetail);

        Task<bool> DeleteEmployeeVpfDetail(Guid guidEmployeeVpfDetailId);



        ////


        Task<EmployeePfDetail> CreateEmployeePfDetail(EmployeePfDetail employeePfDetail);
        List<EmployeePfDetail> EmployeePfDetailList();
        Task<List<Audit_Employeevpfdetail>> GetAudit_EmployeevpfdetailAsync();

        Task<List<Audit_Employeepfdetail>> GetAudit_EmployeepfdetailAsync();

        Task<EmployeePfDetail> EmployeePfDetailById(Guid guidEmployeePfDetailId);

        List<EmployeePfDetail> EmployeePfDetailListbyEmployeeId(Guid EmployeeId);


        Task<EmployeePfDetail> EmployeePfDetailUpdate(EmployeePfDetail employeePfDetail);

        Task<bool> DeleteEmployeePfDetail(Guid guidEmployeePfDetailId);


    }
}
