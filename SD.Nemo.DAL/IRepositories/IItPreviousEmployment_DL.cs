using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IItPreviousEmployment_DL
    {
        Task<ItPreviousEmployment> CreateItPreviousEmployment(ItPreviousEmployment itPreviousEmployment);
        List<ItPreviousEmployment> ItPreviousEmploymentList();
        Task<ItPreviousEmployment> ItPreviousEmploymentById(Guid guidItPreviousEmployment);

        Task<ItPreviousEmployment> ItPreviousEmploymentUpdate(ItPreviousEmployment itPreviousEmployment);

        Task<bool> DeleteItPreviousEmployment(Guid guidItPreviousEmployment);

        List<ItPreviousEmployment> ItPreviousEmploymentListByEmployeeId(Guid EmployeeId);


    }
}
