using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ITax_DL
    {
        Task<ProfessionalTax> CreateProfessionalTax(ProfessionalTax professionalTax);
        List<ProfessionalTax> ProfessionalTaxList();
        Task<ProfessionalTax> ProfessionalTaxById(Guid guidprofessionalTaxId);

        Task<ProfessionalTax> ProfessionalTaxUpdate(ProfessionalTax professionalTax);

        Task<bool> DeleteProfessionalTax(Guid guidprofessionalTaxId);


        //////


        Task<ProfessionalTaxSlab> CreateProfessionalTaxSlab(ProfessionalTaxSlab professionalTaxSlab);
        List<ProfessionalTaxSlab> ProfessionalTaxSlabList();
        Task<ProfessionalTaxSlab> ProfessionalTaxSlabById(Guid guidprofessionalTaxSlabId);

        Task<ProfessionalTaxSlab> ProfessionalTaxSlabUpdate(ProfessionalTaxSlab professionalTaxSlab);

        Task<bool> DeleteProfessionalTaxSlab(Guid guidprofessionalTaxSlabId);



    }
}
