using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class AddressDetail_BL: IAddressDetail_BL
    {
        private readonly IAddressDetail_DL _AddressDetail_DL;
        private readonly IMapper _mapper;


        public AddressDetail_BL(IAddressDetail_DL AddressDetail_DL, IMapper mapper)
        {
            _AddressDetail_DL = AddressDetail_DL;
            _mapper = mapper;
        }

        public async Task<AddressDetailResponseDto> CreateAddressDetail(AddressDetailRequestDto obj_AddressDetailRequestDto)
        {
            var tblAddressDetail = _mapper.Map<AddressDetail>(obj_AddressDetailRequestDto);
            var result = await _AddressDetail_DL.CreateAddressDetail(tblAddressDetail);
            AddressDetailResponseDto addressDetailResponseDto = new AddressDetailResponseDto();
            if (result != null)
            {
                addressDetailResponseDto.IsSuccessfulAddressDetail = true;
            }
            else
            {
                addressDetailResponseDto.Errors = new List<string>();
            }
            return addressDetailResponseDto;

        }


        public List<AddressDetaillFieldResponseDto> AddressDetailList(Guid guidEmployeeId)
        {
            List<AddressDetail> Addressfromdb = _AddressDetail_DL.AddressDetailList(guidEmployeeId);
            List<AddressDetaillFieldResponseDto> addressDetailRequestDto = _mapper.Map<List<AddressDetaillFieldResponseDto>>(Addressfromdb);
            return addressDetailRequestDto;
        }

        public async Task<AddressDetaillFieldResponseDto> AddressDetailById(Guid guidAddressId)
        {
            var Addressrequest = await _AddressDetail_DL.AddressDetailById(guidAddressId);
            AddressDetaillFieldResponseDto addressDetailRequestDto = _mapper.Map<AddressDetaillFieldResponseDto>(Addressrequest);
            return addressDetailRequestDto;
        }

        public async Task<AddressDetailResponseDto> AddressDetailUpdate(AddressDetailRequestDto addressDetailRequestDto)
        {
            AddressDetail tblAddressDetail = _mapper.Map<AddressDetail>(addressDetailRequestDto);

            var result = await _AddressDetail_DL.AddressDetailUpdate(tblAddressDetail);
            AddressDetailResponseDto addressDetailResponseDto = new AddressDetailResponseDto();
            if (result != null)
            {
                addressDetailResponseDto.IsSuccessfulAddressDetail = true;
            }
            else
            {
                addressDetailResponseDto.Errors = new List<string>();
            }
            return addressDetailResponseDto;
        }

        public async Task<bool> DeleteAddressDetail(Guid guidAddressId)
        {
            var AddressToDelet = await _AddressDetail_DL.DeleteAddressDetail(guidAddressId);
            return AddressToDelet != null;

        }

    }
}
