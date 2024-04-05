using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ICustomFormula_BL
    {

        Task<CustomFormulaResponse> CreateCustomFormula(CustomFormulaDto UserForCustomFormula);

        List<CustomFormulaDto> CustomFormulaList();

        Task<CustomFormulaDto> CustomFormulaById(Guid guidCustomFormulaId);

        Task<CustomFormulaResponse> CustomFormulaUpdate(CustomFormulaDto UserForCustomFormula);

        Task<bool> DeletecustomFormula(Guid guidCustomFormulaId);


    }
}
