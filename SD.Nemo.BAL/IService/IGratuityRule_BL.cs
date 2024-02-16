using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IGratuityRule_BL
    {

        Task<GratuityRuleResponse> CreateGratuityRule(GratuityRuleDto UserForGratuityRule);

        List<GratuityRuleDto> GratuityRuleList();

        Task<GratuityRuleDto> GratuityRuleById(Guid guidGratuityRuleId);

        Task<GratuityRuleResponse> GratuityRuleUpdate(GratuityRuleDto UserForGratuityRule);

        Task<bool> DeleteGratuityRule(Guid guidGratuityRuleId);

    }
}
