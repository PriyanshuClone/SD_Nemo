using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IPerquisites_BL
    {
        // Perquisites Head
        Task<PerquisitesHeadResponseDto> CreatePerquisitesHead(PerquisitesHeadRequestDto UserForPerquisitesHead);

        List<PerquisitesHeadRequestDto> PerquisitesHeadList();

        Task<PerquisitesHeadRequestDto> PerquisitesHeadById(Guid GuidPerquisitesHeadId);

        Task<PerquisitesHeadResponseDto> PerquisitesHeadUpdate(PerquisitesHeadRequestDto UserForPerquisitesHead);

        Task<bool> DeletePerquisitesHead(Guid GuidPerquisitesHeadId);

        // Employee Perquisite

        Task<EmployeePerquisiteResponseDto> CreateEmployeePerquisite(EmployeePerquisiteRequestDto UserForEmployeePerquisite);

        List<EmployeePerquisiteRequestDto> EmployeePerquisiteList();

        Task<EmployeePerquisiteRequestDto> EmployeePerquisiteById(Guid GuidPerquisitesCalculationId);

        Task<EmployeePerquisiteResponseDto> EmployeePerquisiteUpdate(EmployeePerquisiteRequestDto UserForEmployeePerquisite);

        Task<bool> DeleteEmployeePerquisite(Guid GuidPerquisitesCalculationId);
    }
}
