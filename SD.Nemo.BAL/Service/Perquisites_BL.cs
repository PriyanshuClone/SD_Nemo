using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Perquisites_BL : IPerquisites_BL
    {
        public readonly IPerquisites_DL _perquisites_DL;
        public readonly IMapper _mapper;

        public Perquisites_BL(IPerquisites_DL perquisites_DL, IMapper mapper)
        {
            _perquisites_DL = perquisites_DL;
            _mapper = mapper;
        }

        // Perquisites Head

        public async Task<PerquisitesHeadResponseDto> CreatePerquisitesHead(PerquisitesHeadRequestDto UserForPerquisitesHead)
        {
            var tblPerquisitesHead = _mapper.Map<PerquisitesHead>(UserForPerquisitesHead);
            var result = await _perquisites_DL.CreatePerquisitesHead(tblPerquisitesHead);
            PerquisitesHeadResponseDto perquisitesHeadResponseDto = new PerquisitesHeadResponseDto();
            if (result != null)
            {
                perquisitesHeadResponseDto.IsSuccessfulPerquisitesHead = true;
            }
            else
            {
                perquisitesHeadResponseDto.Errors = new List<string>();
            }
            return perquisitesHeadResponseDto;
        }

        public List<PerquisitesHeadRequestDto> PerquisitesHeadList()
        {
            List<PerquisitesHead> PerquisitesHeadfromdb = _perquisites_DL.PerquisitesHeadList();
            List<PerquisitesHeadRequestDto> perquisitesHeadRequestDto = _mapper.Map<List<PerquisitesHeadRequestDto>>(PerquisitesHeadfromdb);
            return perquisitesHeadRequestDto;
        }

        public async Task<PerquisitesHeadRequestDto> PerquisitesHeadById(Guid GuidPerquisitesHeadId)
        {
            var PerquisitesHeadrequest = await _perquisites_DL.PerquisitesHeadById(GuidPerquisitesHeadId);
            PerquisitesHeadRequestDto perquisitesHeadRequestDto = _mapper.Map<PerquisitesHeadRequestDto>(PerquisitesHeadrequest);
            return perquisitesHeadRequestDto;
        }

        public async Task<PerquisitesHeadResponseDto> PerquisitesHeadUpdate(PerquisitesHeadRequestDto UserForPerquisitesHead)
        {
            PerquisitesHead perquisitesHead = _mapper.Map<PerquisitesHead>(UserForPerquisitesHead);

            var result = await _perquisites_DL.PerquisitesHeadUpdate(perquisitesHead);
            PerquisitesHeadResponseDto perquisitesHeadResponseDto = new PerquisitesHeadResponseDto();
            if (result != null)
            {
                perquisitesHeadResponseDto.IsSuccessfulPerquisitesHead = true;
            }
            else
            {
                perquisitesHeadResponseDto.Errors = new List<string>();
            }
            return perquisitesHeadResponseDto;
        }

        public async Task<bool> DeletePerquisitesHead(Guid GuidPerquisitesHeadId)
        {
            var EmployeeToDelete = await _perquisites_DL.DeletePerquisitesHead(GuidPerquisitesHeadId);
            return EmployeeToDelete != null;    
        }


        // Employee Perquisite

        public async Task<EmployeePerquisiteResponseDto> CreateEmployeePerquisite(EmployeePerquisiteRequestDto UserForEmployeePerquisite)
        {
            var tblEmployeePerquisite = _mapper.Map<EmployeePerquisite>(UserForEmployeePerquisite);
            var result = await _perquisites_DL.CreateEmployeePerquisite(tblEmployeePerquisite);
            EmployeePerquisiteResponseDto tblEmployeePerquisiteResponseDto = new EmployeePerquisiteResponseDto();
            if (result != null)
            {
                tblEmployeePerquisiteResponseDto.IsSuccessfulEmployeePerquisite = true;
            }
            else
            {
                tblEmployeePerquisiteResponseDto.Errors = new List<string>();
            }
            return tblEmployeePerquisiteResponseDto;
        }

        public List<EmployeePerquisiteRequestDto> EmployeePerquisiteList()
        {
            List<EmployeePerquisite> employeePerquisitefromdb = _perquisites_DL.EmployeePerquisiteList();
            List<EmployeePerquisiteRequestDto> tblEmployeePerquisiteRequestDto = _mapper.Map<List<EmployeePerquisiteRequestDto>>(employeePerquisitefromdb);
            return tblEmployeePerquisiteRequestDto;
        }

        public async Task<EmployeePerquisiteRequestDto> EmployeePerquisiteById(Guid GuidPerquisitesCalculationId)
        {
            var employeePerquisiterequest = await _perquisites_DL.EmployeePerquisiteById(GuidPerquisitesCalculationId);
            EmployeePerquisiteRequestDto tblEmployeePerquisiteRequestDto = _mapper.Map<EmployeePerquisiteRequestDto>(employeePerquisiterequest);
            return tblEmployeePerquisiteRequestDto;
        }

        public async Task<EmployeePerquisiteResponseDto> EmployeePerquisiteUpdate(EmployeePerquisiteRequestDto UserForEmployeePerquisite)
        {
            EmployeePerquisite employeePerquisite = _mapper.Map<EmployeePerquisite>(UserForEmployeePerquisite);

            var result = await _perquisites_DL.EmployeePerquisiteUpdate(employeePerquisite);
            EmployeePerquisiteResponseDto tblEmployeePerquisiteResponseDto = new EmployeePerquisiteResponseDto();
            if (result != null)
            {
                tblEmployeePerquisiteResponseDto.IsSuccessfulEmployeePerquisite = true;
            }
            else
            {
                tblEmployeePerquisiteResponseDto.Errors = new List<string>();
            }
            return tblEmployeePerquisiteResponseDto;
        }

        public async Task<bool> DeleteEmployeePerquisite(Guid GuidPerquisitesCalculationId)
        {
            var employeePerquisiteToDelete = await _perquisites_DL.DeleteEmployeePerquisite(GuidPerquisitesCalculationId);
            return employeePerquisiteToDelete != null;
        }
    }
}
