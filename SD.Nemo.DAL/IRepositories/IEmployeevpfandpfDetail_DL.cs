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
        Task<EmployeeVpfDetail> EmployeeVpfDetailById(Guid guidEmployeeVpfDetailId);

        Task<EmployeeVpfDetail> EmployeeVpfDetailUpdate(EmployeeVpfDetail employeeVpfDetail);

        Task<bool> DeleteEmployeeVpfDetail(Guid guidEmployeeVpfDetailId);



        ////


        Task<EmployeePfDetail> CreateEmployeePfDetail(EmployeePfDetail employeePfDetail);
        List<EmployeePfDetail> EmployeePfDetailList();
        Task<EmployeePfDetail> EmployeePfDetailById(Guid guidEmployeePfDetailId);

        Task<EmployeePfDetail> EmployeePfDetailUpdate(EmployeePfDetail employeePfDetail);

        Task<bool> DeleteEmployeePfDetail(Guid guidEmployeePfDetailId);


    }
}
