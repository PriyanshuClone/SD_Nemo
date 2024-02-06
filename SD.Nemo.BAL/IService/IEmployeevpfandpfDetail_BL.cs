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

    }
}
