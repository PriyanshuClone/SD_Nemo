using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Shift_BL : IShift_BL
    {

        private readonly IShift_DL _Shift_DL;
        private readonly IMapper _mapper;


        public Shift_BL(IShift_DL Shift_DL, IMapper mapper)
        {
            _Shift_DL = Shift_DL;
            _mapper = mapper;
        }

        public async Task<ShiftResponseDto> CreateShift(ShiftDto obj_ShiftDto)
        {
            var shift = _mapper.Map<Shift>(obj_ShiftDto);
            var result = await _Shift_DL.CreateShift(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;

        }

        public List<ShiftDto> ShiftList()
        {
            List<Shift> shiftfromdb = _Shift_DL.ShiftList();
            List<ShiftDto> shiftDtos = _mapper.Map<List<ShiftDto>>(shiftfromdb);
            return shiftDtos;
        }

        public async Task<ShiftDto> ShiftById(Guid ShiftID)
        {
            var shiftfromdb = await _Shift_DL.ShiftById(ShiftID);
            ShiftDto shiftDtos = _mapper.Map<ShiftDto>(shiftfromdb);
            return shiftDtos;
        }



        public async Task<ShiftResponseDto> ShiftUpdate(ShiftDto shiftDto)
        {
            Shift shift = _mapper.Map<Shift>(shiftDto);

            var result = await _Shift_DL.ShiftUpdate(shift);
            ShiftResponseDto shiftResponseDto = new ShiftResponseDto();
            if (result != null)
            {
                shiftResponseDto.IsSuccessfulBonusRule = true;
            }
            else
            {
                shiftResponseDto.Errors = new List<string>();
            }
            return shiftResponseDto;
        }

        public async Task<bool> DeleteShift(Guid ShiftID)
        {
            var shiftToDelet = await _Shift_DL.DeleteShift(ShiftID);
            return shiftToDelet != null;
        }

    }
}
