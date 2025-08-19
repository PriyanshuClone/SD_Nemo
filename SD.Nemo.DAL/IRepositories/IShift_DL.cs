using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IShift_DL
    {
        Task<Shift> CreateShift(Shift shift);
        List<Shift> ShiftList();
        Task<Shift> ShiftById(Guid ShiftID);


        Task<Shift> ShiftUpdate(Shift shift);

        Task<bool> DeleteShift(Guid ShiftID);
    }
}
