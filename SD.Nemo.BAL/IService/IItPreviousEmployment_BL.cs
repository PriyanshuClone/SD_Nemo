using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IItPreviousEmployment_BL
    {
        Task<ItPreviousEmploymentResponse> CreateItPreviousEmployment(ItPreviousEmploymentDto UserForItPreviousEmploymentDto);

        List<ItPreviousEmploymentFieldResponse> ItPreviousEmploymentList();

        Task<ItPreviousEmploymentFieldResponse> ItPreviousEmploymentById(Guid guidItPreviousEmployment);

        Task<ItPreviousEmploymentResponse> ItPreviousEmploymentUpdate(ItPreviousEmploymentDto UserForItPreviousEmploymentDto);

        Task<bool> DeleteItPreviousEmployment(Guid guidItPreviousEmployment);

        List<ItPreviousEmploymentFieldResponse> ItPreviousEmploymentListByEmployeeId(Guid EmployeeId);


    }
}
