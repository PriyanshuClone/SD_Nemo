using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IEmployeevpfandpfDetail_BL
    {

        Task<EmployeeVpfDetailResponse> CreateEmployeeVpfDetail(EmployeeVpfDetailDto UserForEmployeeVpfDetail);

        List<EmployeeVpfDetailDto> EmployeeVpfDetailList();

        List<EmployeeVpfDetailDto> EmployeeVpfDetailListbyEmployeeId(Guid EmployeeId);


        Task<EmployeeVpfDetailDto> EmployeeVpfDetailById(Guid guidEmployeeVpfDetailId);

        Task<EmployeeVpfDetailResponse> EmployeeVpfDetailUpdate(EmployeeVpfDetailDto UserForEmployeeVpfDetail);

        Task<bool> DeleteEmployeeVpfDetail(Guid guidEmployeeVpfDetailId);


        ////EmployeePfDetailDto...........x........................x.........................x........................x...................x


        Task<EmployeePfDetailResponse> CreateEmployeePfDetail(EmployeePfDetailDto UserForEmployeePfDetail);

        List<EmployeePfDetailDto> EmployeePfDetailList();

        List<EmployeePfDetailDto> EmployeePfDetailListbyEmployeeId(Guid EmployeeId);

        Task<List<Audit_Employeevpfdetail>> GetAudit_EmployeevpfdetailAsync();
        Task<List<Audit_Employeepfdetail>> GetAudit_EmployeepfdetailAsync();
        Task<List<Audit_Employeepfdetail>> GetAudit_Audit_EmployeepfdetailIdAsync(Guid id);
        Task<List<Audit_EmployeeEsiDetail>> GetAudit_EmployeeEsiDetailAsyncIdAsync(Guid id);
        Task<List<Audit_Employeevpfdetail>> GetAudit_Audit_EmployeevpfdetailIdAsync(Guid id);

        Task<EmployeePfDetailDto> EmployeePfDetailById(Guid guidEmployeePfDetailId);

        Task<EmployeePfDetailResponse> EmployeePfDetailUpdate(EmployeePfDetailDto UserForEmployeePfDetail);

        Task<bool> DeleteEmployeePfDetail(Guid guidEmployeePfDetailId);


    }
}
