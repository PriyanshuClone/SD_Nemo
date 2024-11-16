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
    public class AttendenceSource_BL:IAttendenceSource_BL
    {

        private readonly IAttendenceSource_DL _attendence;
        private readonly IMapper _mapper;

        public AttendenceSource_BL(IAttendenceSource_DL attendence, IMapper mapper)
        {
            _attendence = attendence;
            _mapper = mapper;

        }

        public async Task AddAttendenceAsync(AttendenceSourceDto attendenceDto)
        {
            var attendence = _mapper.Map<AttendenceSource>(attendenceDto);
            await _attendence.AddAttendenceAsync(attendence);
        }

        public async Task DeleteAttendenceAsync(Guid id)
        {
            await _attendence.DeleteAttendenceAsync(id);
        }

        public async Task<AttendenceSourceDto> GetAttendenceByIdAsync(Guid id)
        {
            var attendence = await _attendence.GetAttendenceByIdAsync(id);
            if (attendence == null)
            {
                return null;
            }
            return _mapper.Map<AttendenceSourceDto>(attendence);
        }
        public async Task<IEnumerable<AttendenceSourceDto>> GetAttendencesAsync()
        {
            var attendences = await _attendence.GetAttendencesAsync();
            var attendenceDtos = _mapper.Map<IEnumerable<AttendenceSourceDto>>(attendences);
            return attendenceDtos;
        }
        public async Task UpdateAttendenceAsync(Guid id, AttendenceSourceDto attendenceDto)
        {
            var attendence = await _attendence.GetAttendenceByIdAsync(id);
            if (attendence == null)
            {
                return;
            }
            _mapper.Map(attendenceDto, attendence);

            await _attendence.UpdateAttendenceAsync(attendence);
        }


        //Employeemovement BAL code ----
        public async Task CreateMovementAsync(EmployeeMovementDto movementDto)
        {
            var movement = _mapper.Map<EmployeeMovement>(movementDto);
            await _attendence.CreateMovementAsync(movement);
        }

        public async Task<List<EmployeeMovementDto>> GetMovementsByEmployeeIdAsync(Guid employeeId)
        {
            var movements = await _attendence.GetMovementsByEmployeeIdAsync(employeeId);
            return _mapper.Map<List<EmployeeMovementDto>>(movements);
        }

        public async Task<List<EmployeeMovementDto>> GetAllMovementsAsync()
        {
            var movements = await _attendence.GetAllMovementsAsync();
            return _mapper.Map<List<EmployeeMovementDto>>(movements);
        }
    }
}
