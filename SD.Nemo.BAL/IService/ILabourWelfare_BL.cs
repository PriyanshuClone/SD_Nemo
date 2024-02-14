using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ILabourWelfare_BL
    {
        Task<LabourWelfareResponse> CreateLabourWelfare(LabourWelfareDto UserForLabourWelfareD);

        List<LabourWelfarefieldResponseDto> LabourWelfareList();

        Task<LabourWelfareDto> LabourWelfareById(Guid guidLabourWelfareId);

        Task<LabourWelfareResponse> LabourWelfareUpdate(LabourWelfareDto UserForLabourWelfareD);

        Task<bool> DeleteLabourWelfare(Guid guidLabourWelfareId);
    }
}
