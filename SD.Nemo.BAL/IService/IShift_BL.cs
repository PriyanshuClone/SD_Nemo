using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IShift_BL
    {
        Task<ShiftResponseDto> CreateShift(ShiftDto UserForShiftDto);

        List<ShiftDto> ShiftList();

        Task<ShiftDto> ShiftById(Guid ShiftID);


        Task<ShiftResponseDto> ShiftUpdate(ShiftDto UserForShiftDto);

        Task<bool> DeleteShift(Guid ShiftID);

    }
}
