using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IGratuityRule_DL
    {

        Task<GratuityRule> CreateGratuityRule(GratuityRule gratuityRule);
        List<GratuityRule> GratuityRuleList();
        Task<GratuityRule> GratuityRuleById(Guid guidGratuityRuleId);

        Task<GratuityRule> GratuityRuleUpdate(GratuityRule gratuityRule);

        Task<bool> DeleteGratuityRule(Guid guidGratuityRuleId);

    }
}
