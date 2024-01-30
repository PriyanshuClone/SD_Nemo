using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class ItInvestment_BL : IItInvestment_BL
    {
        private readonly IItInvestment_DL _ItInvestment_DL;
        private readonly IMapper _mapper;


        public ItInvestment_BL(IItInvestment_DL ItInvestment_DL, IMapper mapper)
        {
            _ItInvestment_DL = ItInvestment_DL;
            _mapper = mapper;
        }

        public async Task<ItInvestmentSectionResponse> CreateItInvestmentSection(ItInvestmentSectionDto obj_ItInvestmentSectionDto)
        {
            var itInvestmentSection = _mapper.Map<ItInvestmentSection>(obj_ItInvestmentSectionDto);
            var result = await _ItInvestment_DL.CreateItInvestmentSection(itInvestmentSection);
            ItInvestmentSectionResponse itInvestmentSectionResponse = new ItInvestmentSectionResponse();
            if (result != null)
            {
                itInvestmentSectionResponse.IsSuccessfulItInvestmentSection = true;
            }
            else
            {
                itInvestmentSectionResponse.Errors = new List<string>();
            }
            return itInvestmentSectionResponse;

        }

        public List<ItInvestmentSectionDto> ItInvestmentSectionList()
        {
            List<ItInvestmentSection> ItInvestmentSectionfromdb = _ItInvestment_DL.ItInvestmentSectionList();
            List<ItInvestmentSectionDto> itInvestmentSectionDtos = _mapper.Map<List<ItInvestmentSectionDto>>(ItInvestmentSectionfromdb);
            return itInvestmentSectionDtos;
        }

        public async Task<ItInvestmentSectionDto> ItInvestmentSectionById(Guid guidItInvestmentSectionId)
        {
            var ItInvestmentSectionrequest = await _ItInvestment_DL.ItInvestmentSectionById(guidItInvestmentSectionId);
            ItInvestmentSectionDto itInvestmentSectionDto = _mapper.Map<ItInvestmentSectionDto>(ItInvestmentSectionrequest);
            return itInvestmentSectionDto;
        }

        public async Task<ItInvestmentSectionResponse> ItInvestmentSectionUpdate(ItInvestmentSectionDto itInvestmentSectionDto)
        {
            ItInvestmentSection itInvestmentSection = _mapper.Map<ItInvestmentSection>(itInvestmentSectionDto);

            var result = await _ItInvestment_DL.ItInvestmentSectionUpdate(itInvestmentSection);
            ItInvestmentSectionResponse itInvestmentSectionResponse = new ItInvestmentSectionResponse();
            if (result != null)
            {
                itInvestmentSectionResponse.IsSuccessfulItInvestmentSection = true;
            }
            else
            {
                itInvestmentSectionResponse.Errors = new List<string>();
            }
            return itInvestmentSectionResponse;
        }

        public async Task<bool> DeleteitInvestmentSection(Guid guidItInvestmentSectionId)
        {
            var ItInvestmentSectionToDelet = await _ItInvestment_DL.DeleteitInvestmentSection(guidItInvestmentSectionId);
            return ItInvestmentSectionToDelet != null;

           
        }


        ////ItInvestmentOption........x.............................x..................x....................x...x


        public async Task<ItInvestmentOptionResponse> CreateItInvestmentOption(ItInvestmentOptionDto obj_ItInvestmentOptionDto)
        {
            var itInvestmentOption = _mapper.Map<ItInvestmentOption>(obj_ItInvestmentOptionDto);
            var result = await _ItInvestment_DL.CreateItInvestmentOption(itInvestmentOption);
            ItInvestmentOptionResponse itInvestmentOptionResponse = new ItInvestmentOptionResponse();
            if (result != null)
            {
                itInvestmentOptionResponse.IsSuccessfulItInvestmentOption = true;
            }
            else
            {
                itInvestmentOptionResponse.Errors = new List<string>();
            }
            return itInvestmentOptionResponse;

        }

        public List<ItInvestmentOptionDto> ItInvestmentOptionList()
        {
            List<ItInvestmentOption> ItInvestmentOptionfromdb = _ItInvestment_DL.ItInvestmentOptionList();
            List<ItInvestmentOptionDto> itInvestmentOptionDtos = _mapper.Map<List<ItInvestmentOptionDto>>(ItInvestmentOptionfromdb);
            return itInvestmentOptionDtos;
        }

        public async Task<ItInvestmentOptionDto> ItInvestmentOptionById(Guid ItInvestmentOptionId)
        {
            var ItInvestmentOptionrequest = await _ItInvestment_DL.ItInvestmentOptionById(ItInvestmentOptionId);
            ItInvestmentOptionDto itInvestmentOptionDto = _mapper.Map<ItInvestmentOptionDto>(ItInvestmentOptionrequest);
            return itInvestmentOptionDto;
        }

        public async Task<ItInvestmentOptionResponse> ItInvestmentOptionUpdate(ItInvestmentOptionDto itInvestmentOptionDto)
        {
            ItInvestmentOption itInvestmentOption = _mapper.Map<ItInvestmentOption>(itInvestmentOptionDto);

            var result = await _ItInvestment_DL.ItInvestmentOptionUpdate(itInvestmentOption);
            ItInvestmentOptionResponse itInvestmentOptionResponse = new ItInvestmentOptionResponse();
            if (result != null)
            {
                itInvestmentOptionResponse.IsSuccessfulItInvestmentOption = true;
            }
            else
            {
                itInvestmentOptionResponse.Errors = new List<string>();
            }
            return itInvestmentOptionResponse;
        }

        public async Task<bool> DeleteitInvestmentOption(Guid ItInvestmentOptionId)
        {
            var ItInvestmentOptionToDelet = await _ItInvestment_DL.DeleteitInvestmentOption(ItInvestmentOptionId);
            return ItInvestmentOptionToDelet != null;


        }


        ////ItInvestmentAmountDto.................x..................x...................x.....................x



        public async Task<ItInvestmentAmountResponse> CreateItInvestmentAmount(ItInvestmentAmountDto obj_ItInvestmentAmountDto)
        {
            var itInvestmentAmount = _mapper.Map<ItInvestmentAmount>(obj_ItInvestmentAmountDto);
            var result = await _ItInvestment_DL.CreateItInvestmentAmount(itInvestmentAmount);
            ItInvestmentAmountResponse itInvestmentAmountResponse = new ItInvestmentAmountResponse();
            if (result != null)
            {
                itInvestmentAmountResponse.IsSuccessfulItInvestmentAmount = true;
            }
            else
            {
                itInvestmentAmountResponse.Errors = new List<string>();
            }
            return itInvestmentAmountResponse;

        }

        public List<ItInvestmentAmountDto> ItInvestmentAmountList()
        {
            List<ItInvestmentAmount> ItInvestmentAmountfromdb = _ItInvestment_DL.ItInvestmentAmountList();
            List<ItInvestmentAmountDto> itInvestmentAmountDtos = _mapper.Map<List<ItInvestmentAmountDto>>(ItInvestmentAmountfromdb);
            return itInvestmentAmountDtos;
        }

        public async Task<ItInvestmentAmountDto> ItInvestmentAmountById(Guid ItInvestmentAmountId)
        {
            var ItInvestmentAmountrequest = await _ItInvestment_DL.ItInvestmentAmountById(ItInvestmentAmountId);
            ItInvestmentAmountDto itInvestmentAmountDto = _mapper.Map<ItInvestmentAmountDto>(ItInvestmentAmountrequest);
            return itInvestmentAmountDto;
        }

        public async Task<ItInvestmentAmountResponse> ItInvestmentAmountUpdate(ItInvestmentAmountDto itInvestmentAmountDto)
        {
            ItInvestmentAmount itInvestmentAmount = _mapper.Map<ItInvestmentAmount>(itInvestmentAmountDto);

            var result = await _ItInvestment_DL.ItInvestmentAmountUpdate(itInvestmentAmount);
            ItInvestmentAmountResponse itInvestmentAmountResponse = new ItInvestmentAmountResponse();
            if (result != null)
            {
                itInvestmentAmountResponse.IsSuccessfulItInvestmentAmount = true;
            }
            else
            {
                itInvestmentAmountResponse.Errors = new List<string>();
            }
            return itInvestmentAmountResponse;
        }

        public async Task<bool> DeleteitInvestmentAmount(Guid ItInvestmentAmountId)
        {
            var ItInvestmentAmountToDelet = await _ItInvestment_DL.DeleteitInvestmentAmount(ItInvestmentAmountId);
            return ItInvestmentAmountToDelet != null;


        }




        ////ItOtherSourcesOfIncomeHeadDto.................x..................x...................x.....................x



        public async Task<ItOtherSourcesOfIncomeHeadResponse> CreateItOtherSourcesOfIncomeHead(ItOtherSourcesOfIncomeHeadDto obj_ItOtherSourcesOfIncomeHeadDto)
        {
            var otherSourcesOfIncomeHead = _mapper.Map<ItOtherSourcesOfIncomeHead>(obj_ItOtherSourcesOfIncomeHeadDto);
            var result = await _ItInvestment_DL.CreateItOtherSourcesOfIncomeHead(otherSourcesOfIncomeHead);
            ItOtherSourcesOfIncomeHeadResponse otherSourcesOfIncomeHeadResponse = new ItOtherSourcesOfIncomeHeadResponse();
            if (result != null)
            {
                otherSourcesOfIncomeHeadResponse.IsSuccessfulItOtherSourcesOfIncomeHead = true;
            }
            else
            {
                otherSourcesOfIncomeHeadResponse.Errors = new List<string>();
            }
            return otherSourcesOfIncomeHeadResponse;

        }

        public List<ItOtherSourcesOfIncomeHeadDto> ItOtherSourcesOfIncomeHeadList()
        {
            List<ItOtherSourcesOfIncomeHead> ItOtherSourcesOfIncomeHeadfromdb = _ItInvestment_DL.ItOtherSourcesOfIncomeHeadList();
            List<ItOtherSourcesOfIncomeHeadDto> itOtherSourcesOfIncomeHeads = _mapper.Map<List<ItOtherSourcesOfIncomeHeadDto>>(ItOtherSourcesOfIncomeHeadfromdb);
            return itOtherSourcesOfIncomeHeads;
        }

        public async Task<ItOtherSourcesOfIncomeHeadDto> ItOtherSourcesOfIncomeHeadById(Guid ItOtherSourcesOfIncomeHeadId)
        {
            var IItOtherSourcesOfIncomeHeadrequest = await _ItInvestment_DL.ItOtherSourcesOfIncomeHeadById(ItOtherSourcesOfIncomeHeadId);
            ItOtherSourcesOfIncomeHeadDto otherSourcesOfIncomeHeadDto = _mapper.Map<ItOtherSourcesOfIncomeHeadDto>(IItOtherSourcesOfIncomeHeadrequest);
            return otherSourcesOfIncomeHeadDto;
        }

        public async Task<ItOtherSourcesOfIncomeHeadResponse> ItOtherSourcesOfIncomeHeadUpdate(ItOtherSourcesOfIncomeHeadDto otherSourcesOfIncomeHeadDto)
        {
            ItOtherSourcesOfIncomeHead otherSourcesOfIncomeHead = _mapper.Map<ItOtherSourcesOfIncomeHead>(otherSourcesOfIncomeHeadDto);

            var result = await _ItInvestment_DL.ItOtherSourcesOfIncomeHeadUpdate(otherSourcesOfIncomeHead);
            ItOtherSourcesOfIncomeHeadResponse otherSourcesOfIncomeHeadResponse = new ItOtherSourcesOfIncomeHeadResponse();
            if (result != null)
            {
                otherSourcesOfIncomeHeadResponse.IsSuccessfulItOtherSourcesOfIncomeHead = true;
            }
            else
            {
                otherSourcesOfIncomeHeadResponse.Errors = new List<string>();
            }
            return otherSourcesOfIncomeHeadResponse;
        }

        public async Task<bool> DeleteItOtherSourcesOfIncomeHead(Guid ItOtherSourcesOfIncomeHeadId)
        {
            var ItOtherSourcesOfIncomeHeadDtoToDelet = await _ItInvestment_DL.DeleteItOtherSourcesOfIncomeHead(ItOtherSourcesOfIncomeHeadId);
            return ItOtherSourcesOfIncomeHeadDtoToDelet != null;


        }





        ////ItOtherSourcesOfIncomeAmountDto.................x..................x...................x.....................x



        public async Task<ItOtherSourcesOfIncomeAmountResponse> CreateItOtherSourcesOfIncomeAmount(ItOtherSourcesOfIncomeAmountDto obj_ItOtherSourcesOfIncomeAmountDto)
        {
            var otherSourcesOfIncomeAmount = _mapper.Map<ItOtherSourcesOfIncomeAmount>(obj_ItOtherSourcesOfIncomeAmountDto);
            var result = await _ItInvestment_DL.CreateItOtherSourcesOfIncomeAmount(otherSourcesOfIncomeAmount);
            ItOtherSourcesOfIncomeAmountResponse otherSourcesOfIncomeAmountResponse = new ItOtherSourcesOfIncomeAmountResponse();
            if (result != null)
            {
                otherSourcesOfIncomeAmountResponse.IsSuccessfulItOtherSourcesOfIncomeAmount = true;
            }
            else
            {
                otherSourcesOfIncomeAmountResponse.Errors = new List<string>();
            }
            return otherSourcesOfIncomeAmountResponse;

        }

        public List<ItOtherSourcesOfIncomeAmountDto> ItOtherSourcesOfIncomeAmountList()
        {
            List<ItOtherSourcesOfIncomeAmount> ItOtherSourcesOfIncomeAmountfromdb = _ItInvestment_DL.ItOtherSourcesOfIncomeAmountList();
            List<ItOtherSourcesOfIncomeAmountDto> itOtherSourcesOfIncomeAmounts = _mapper.Map<List<ItOtherSourcesOfIncomeAmountDto>>(ItOtherSourcesOfIncomeAmountfromdb);
            return itOtherSourcesOfIncomeAmounts;
        }

        public async Task<ItOtherSourcesOfIncomeAmountDto> ItOtherSourcesOfIncomeAmountById(Guid ItOtherSourcesOfIncomeAmountId)
        {
            var ItOtherSourcesOfIncomeAmountrequest = await _ItInvestment_DL.ItOtherSourcesOfIncomeAmountById(ItOtherSourcesOfIncomeAmountId);
            ItOtherSourcesOfIncomeAmountDto itOtherSourcesOfIncomeAmountDto = _mapper.Map<ItOtherSourcesOfIncomeAmountDto>(ItOtherSourcesOfIncomeAmountrequest);
            return itOtherSourcesOfIncomeAmountDto;
        }

        public async Task<ItOtherSourcesOfIncomeAmountResponse> ItOtherSourcesOfIncomeAmountUpdate(ItOtherSourcesOfIncomeAmountDto otherSourcesOfIncomeAmountDto)
        {
            ItOtherSourcesOfIncomeAmount otherSourcesOfIncomeAmount = _mapper.Map<ItOtherSourcesOfIncomeAmount>(otherSourcesOfIncomeAmountDto);

            var result = await _ItInvestment_DL.ItOtherSourcesOfIncomeAmountUpdate(otherSourcesOfIncomeAmount);
            ItOtherSourcesOfIncomeAmountResponse otherSourcesOfIncomeAmountResponse = new ItOtherSourcesOfIncomeAmountResponse();
            if (result != null)
            {
                otherSourcesOfIncomeAmountResponse.IsSuccessfulItOtherSourcesOfIncomeAmount = true;
            }
            else
            {
                otherSourcesOfIncomeAmountResponse.Errors = new List<string>();
            }
            return otherSourcesOfIncomeAmountResponse;
        }

        public async Task<bool> DeleteItOtherSourcesOfIncomeAmount(Guid ItOtherSourcesOfIncomeAmountId)
        {
            var ItOtherSourcesOfIncomeAmountToDelet = await _ItInvestment_DL.DeleteItOtherSourcesOfIncomeAmount(ItOtherSourcesOfIncomeAmountId);
            return ItOtherSourcesOfIncomeAmountToDelet != null;


        }



    }
}
