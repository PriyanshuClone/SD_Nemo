using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ITax_BL
    {
        //........................................x.............................................x......................................x........................................x........................x
        Task<ProfessionalTaxResponse> CreateTDSStandardDeduction(TDSStandardDeductionDto UserForProfessionalTax);

        List<TDSStandardDeductionDto> TDSStandardDeductionList();

        Task<TDSStandardDeductionDto> TDSStandardDeductionListById(Guid TDSStandardDeductionID);

        Task<ProfessionalTaxResponse> TDSStandardDeductionUpdate(TDSStandardDeductionDto UserForProfessionalTax);




        //.........................................x..............................................x.........................................x....................................x......................x
        Task<ProfessionalTaxResponse> CreateProfessionalTax(ProfessionalTaxDto UserForProfessionalTax);

        List<ProfessionalTaxDto> ProfessionalTaxList();

        Task<ProfessionalTaxDto> ProfessionalTaxById(Guid guidprofessionalTaxId);

        Task<ProfessionalTaxResponse> ProfessionalTaxUpdate(ProfessionalTaxDto UserForProfessionalTax);

        Task<bool> DeleteProfessionalTax(Guid guidprofessionalTaxId);




        Task<ProfessionalTaxSlabResponse> CreateProfessionalTaxSlab(ProfessionalTaxSlabDto UserForProfessionalTaxSlabDto);

        List<ProfessionalTaxSlabDto> ProfessionalTaxSlabList();

        Task<ProfessionalTaxSlabDto> ProfessionalTaxSlabById(Guid guidprofessionalTaxSlabId);

        Task<ProfessionalTaxSlabResponse> ProfessionalTaxSlabUpdate(ProfessionalTaxSlabDto UserForProfessionalTaxSlabDto);

        Task<bool> DeleteProfessionalTaxSlab(Guid guidprofessionalTaxSlabId);


    }
}
