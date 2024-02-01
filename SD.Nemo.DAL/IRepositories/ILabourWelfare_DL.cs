using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ILabourWelfare_DL
    {

        Task<LabourWelfare> CreateLabourWelfare(LabourWelfare labourWelfare);
        List<LabourWelfare> LabourWelfareList();
        Task<LabourWelfare> LabourWelfareById(Guid guidLabourWelfareId);

        Task<LabourWelfare> LabourWelfareUpdate(LabourWelfare labourWelfare);

        Task<bool> DeleteLabourWelfare(Guid guidLabourWelfareId);

    }
}
