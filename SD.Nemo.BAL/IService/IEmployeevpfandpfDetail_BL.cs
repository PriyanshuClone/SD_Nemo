using SD.Nemo.BAL.DtoModels;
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

        Task<EmployeeVpfDetailDto> EmployeeVpfDetailById(Guid guidEmployeeVpfDetailId);

        Task<EmployeeVpfDetailResponse> EmployeeVpfDetailUpdate(EmployeeVpfDetailDto UserForEmployeeVpfDetail);

        Task<bool> DeleteEmployeeVpfDetail(Guid guidEmployeeVpfDetailId);


        ////EmployeePfDetailDto...........x........................x.........................x........................x...................x


        Task<EmployeePfDetailResponse> CreateEmployeePfDetail(EmployeePfDetailDto UserForEmployeePfDetail);

        List<EmployeePfDetailDto> EmployeePfDetailList();

        Task<EmployeePfDetailDto> EmployeePfDetailById(Guid guidEmployeePfDetailId);

        Task<EmployeePfDetailResponse> EmployeePfDetailUpdate(EmployeePfDetailDto UserForEmployeePfDetail);

        Task<bool> DeleteEmployeePfDetail(Guid guidEmployeePfDetailId);


    }
}
