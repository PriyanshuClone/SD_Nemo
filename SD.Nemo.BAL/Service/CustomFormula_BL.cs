using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class CustomFormula_BL : ICustomFormula_BL
    {

        private readonly ICustomFormula_DL _CustomFormula_DL;
        private readonly IMapper _mapper;


        public CustomFormula_BL(ICustomFormula_DL CustomFormula_DL, IMapper mapper)
        {
            _CustomFormula_DL = CustomFormula_DL;
            _mapper = mapper;
        }

        public async Task<CustomFormulaResponse> CreateCustomFormula(CustomFormulaDto obj_CustomFormulaDto)
        {
            CustomFormulaResponse customFormulaResponse = new CustomFormulaResponse();
            try
            {
                var customFormula = _mapper.Map<CustomFormula>(obj_CustomFormulaDto);
                var result = await _CustomFormula_DL.CreateCustomFormula(customFormula);

                if (result != null)
                {
                    customFormulaResponse.IsSuccessfulCustomFormula = true;
                }


            }
            catch (Exception ex)
            {
                customFormulaResponse.IsSuccessfulCustomFormula = false;
                customFormulaResponse.Errors = new string[] { ex.Message.ToString() };
                // companyResponseDto.Errors.app(new[] { ex.Message.ToString() } );
            }
            return customFormulaResponse;
        }

        public List<CustomFormulaDto> CustomFormulaList()
        {
            List<CustomFormula> CustomFormulafromdb = _CustomFormula_DL.CustomFormulaList();
            List<CustomFormulaDto> customFormulaDtos = _mapper.Map<List<CustomFormulaDto>>(CustomFormulafromdb);
            return customFormulaDtos;
        }

        public async Task<CustomFormulaDto> CustomFormulaById(Guid guidCustomFormulaId)
        {
            var customFormulaDto = await _CustomFormula_DL.CustomFormulaById(guidCustomFormulaId);
            CustomFormulaDto customFormulaDto1 = _mapper.Map<CustomFormulaDto>(customFormulaDto);
            return customFormulaDto1;
        }

        public async Task<CustomFormulaResponse> CustomFormulaUpdate(CustomFormulaDto customFormulaDto)
        {
            //_companyService_DL.CompanyUpdate = EntityState.Modified;
            CustomFormula customFormula = _mapper.Map<CustomFormula>(customFormulaDto);

            var result = await _CustomFormula_DL.CustomFormulaUpdate(customFormula);
            CustomFormulaResponse customFormulaResponse = new CustomFormulaResponse();
            if (result != null)
            {
                customFormulaResponse.IsSuccessfulCustomFormula = true;
            }
            else
            {
                customFormulaResponse.Errors = new List<string>();
            }
            return customFormulaResponse;
        }

        public async Task<bool> DeletecustomFormula(Guid guidCustomFormulaId)
        {
            var customFormulaDtoToDelet = await _CustomFormula_DL.DeletecustomFormula(guidCustomFormulaId);
            return customFormulaDtoToDelet != null;

          
        }



    }
}
