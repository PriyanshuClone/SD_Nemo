using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IAttendenceSource_DL
    {
        Task AddAttendenceAsync(AttendenceSource attendence);
        Task<IEnumerable<AttendenceSource>> GetAttendencesAsync();
        Task<AttendenceSource> GetAttendenceByIdAsync(Guid id);
        Task UpdateAttendenceAsync(AttendenceSource attendence);
        Task DeleteAttendenceAsync(Guid id);

        //EmployeeMovement DAl interface---
        Task CreateMovementAsync(EmployeeMovement movement);

        Task<List<EmployeeMovement>> GetMovementsByEmployeeIdAsync(Guid employeeId);
        Task<List<EmployeeMovement>> GetAllMovementsAsync();
    }
}
