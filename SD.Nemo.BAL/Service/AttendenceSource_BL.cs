using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class AttendenceSource_BL : IAttendenceSource_BL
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


        ////Employee movement Register

        public async Task<List<EmployeeMovemenetRegisterDto>> EmployeeMovementRegister()
        {
            try
            {
                var movements = await _attendence.EmployeeMovemenetRegister();

                if (movements == null || !movements.Any())
                {
                    throw new Exception("No records found");
                }

                var groupedMovements = movements
                    .GroupBy(m => m.EmployeeId)
                    .Select(g => new EmployeeMovemenetRegisterDto
                    {
                        EmployeeId = g.Key,
                        EmployeeCode = g.First().EmployeeBasicDetails?.EmployeeCode ?? "Not Provided",
                        EmployeeName = $"{g.First().EmployeeBasicDetails?.EmployeeFirstName ?? "Not Provided"} " +
                        $"{g.First().EmployeeBasicDetails?.EmployeeLastName ?? "Not Provided"}",

                        Movements = g.Select(m => new MovementDto
                        {
                            MovementID = m.MovementID,      
                            SourceID = m.SourceID,           
                            Time=m.MovementTime,
                            Type = m.MovementType,
                            Source = m.AttendanceSources?.Type ?? "Not Provided"
                        }).ToList(),
                        
                    }).ToList();

                return groupedMovements;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving employee movement data.", ex);
            }
        }



        //Employee Daily Summary
        public async Task<List<EmployeeDailySummaryDto>> GetEmployeeMovementSummary()
        {
            try
            {
                var movements = await _attendence.EmployeeDailySummary(); 

                if (movements == null || !movements.Any())
                {
                    throw new Exception("No records found");
                }

                var employeeSummaries = movements
                    .GroupBy(m => m.EmployeeId)
                    .Select(g => new EmployeeDailySummaryDto
                    {
                        EmployeeId = g.Key,
                        MovementID = g.First().MovementID,
                        SourceID = g.First().SourceID,

                        EmployeeCode = g.First().EmployeeBasicDetails?.EmployeeCode ?? "Not Provided",
                        EmployeeName = $"{g.First().EmployeeBasicDetails?.EmployeeFirstName ?? "Not Provided"} " +
                                       $"{g.First().EmployeeBasicDetails?.EmployeeLastName ?? "Not Provided"}",

                        FirstIn = g.Where(m => m.MovementType == "IN")
                                   .OrderBy(m => m.MovementTime)
                                   .FirstOrDefault()?.MovementTime.ToString("hh:mm tt") ?? "Not Available",

                        LastOut = g.Where(m => m.MovementType == "OUT")
                                    .OrderByDescending(m => m.MovementTime)
                                    .FirstOrDefault()?.MovementTime.ToString("hh:mm tt") ?? "Not Available",
                        TotalHours = CalculateTotalHours(
                            g.Where(m => m.MovementType == "IN")
                             .OrderBy(m => m.MovementTime)
                             .FirstOrDefault()?.MovementTime,
                            g.Where(m => m.MovementType == "OUT")
                             .OrderByDescending(m => m.MovementTime)
                             .FirstOrDefault()?.MovementTime
                        )
                    }).ToList();

                return employeeSummaries;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving employee movement data.", ex);
            }
        }

        private string CalculateTotalHours(DateTime? firstIn, DateTime? lastOut)
        {
            if (firstIn.HasValue && lastOut.HasValue)
            {
                var duration = lastOut.Value - firstIn.Value;
                return duration.ToString(@"hh\:mm");  
            }
            return "Not Available";
        }


       



    }
}
