using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ICustomFormula_DL
    {

        Task<CustomFormula> CreateCustomFormula(CustomFormula customFormula);
        List<CustomFormula> CustomFormulaList();
        Task<CustomFormula> CustomFormulaById(Guid guidCustomFormulaId);

        Task<CustomFormula> CustomFormulaUpdate(CustomFormula customFormula);

        Task<bool> DeletecustomFormula(Guid guidCustomFormulaId);


    }
}
