using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IDepartment_BL
    {

        Task<DepartmentResponseDto> CreateDepartment(DepartmentDto UserForDepartment);

        List<DepartmentDto> DepartmentList();

        Task<DepartmentDto> DepartmentById(Guid guidDepartmentById);

        Task<DepartmentResponseDto> DepartmentUpdate(DepartmentDto UserForDepartment);

        Task<bool> DeleteDepartment(Guid guidDepartmentById);

       
    }
}
