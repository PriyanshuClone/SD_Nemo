using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IDepartment_DL
    {

        Task<Department> CreateDepartment(Department department);
        List<Department> DepartmentList();
        Task<Department> DepartmentById(Guid guidDepartmentById);

        Task<Department> DepartmentUpdate(Department department);

        Task<bool> DeleteDepartment(Guid guidDepartmentById);


    }
}
