using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class EmpployeeSelfService_BL : IEmployeeSelfservice_BL
    {
        private readonly IEmployeeSelfService_DL _employeeSelfService_DL;
        private readonly IMapper _mapper;

        public EmpployeeSelfService_BL(IEmployeeSelfService_DL employeeSelfService_DL, IMapper mapper)
        {
            _employeeSelfService_DL = employeeSelfService_DL;
            _mapper = mapper;
        }


        public async Task<EmployeeSelfDTO> GetEmployeeById(Guid employeeId)
        {
            var employeeEntity = await _employeeSelfService_DL.GetEmployeeById(employeeId);

            if (employeeEntity == null)
            {
                return null;
            }
            var addressDetail = employeeEntity.AddressDetailes?.FirstOrDefault();
            var familyDetail = employeeEntity.EmployeeFamilyDetails?.FirstOrDefault();
            var familyContact = familyDetail?.EmployeeContactDetailsFamilies?.FirstOrDefault();
            var contactDetail = employeeEntity.EmployeeContactDetails?.FirstOrDefault();
            var personalDetail = employeeEntity.EmployeePersonalDetails?.FirstOrDefault();

            EmployeeSelfDTO employeeDTO = new EmployeeSelfDTO
            {
                employeeId = employeeEntity.EmployeeId,
                EmployeeFirstName = employeeEntity.EmployeeFirstName,
                EmployeeLastName = employeeEntity.EmployeeLastName,
                EmployeeContactDetailsId = contactDetail?.EmployeeContactDetailsId ?? Guid.Empty,
                Email = contactDetail?.PersonalEmailId,
                PrimaryMobileNo = contactDetail?.PrimaryMobileNo,

                AddressId = addressDetail?.Id ?? Guid.Empty,
                AddressLine = addressDetail?.AddressLine,
                PinCode = addressDetail?.PinCode,

                CountryId = addressDetail?.CountryId,
                Country = addressDetail?.Country?.LocationName,

                StateId = addressDetail?.StateId,
                State = addressDetail?.State?.LocationName,

                CityId = addressDetail?.CityId,
                City = addressDetail?.City?.LocationName,

                EmployeeFamilyId = familyDetail?.EmployeeFamilyId ?? Guid.Empty,
                MemberName = familyDetail?.MemberName,
                MemberRelation = familyDetail?.MemberRelation,

                contctfamilyId = familyContact?.Id ?? Guid.Empty,
                MemberEmailId = familyContact?.PersonalEmailId,
                MemberPhoneNo = familyContact?.PrimaryMobileNo,

                EmployeePersonalDetailsId = personalDetail?.EmployeePersonalDetailsId ?? Guid.Empty,
                EmployeePhoto = personalDetail?.EmployeePhoto,
            };

            return employeeDTO;
        }


        public async Task<bool> UpdateEmployee(UpdateEmployeeDTO model)
        {
            var employee = await _employeeSelfService_DL.GetEmployeeById(model.EmployeeId);
            if (employee == null)
            {
                return false;
            }

            employee.EmployeeFirstName = model.EmployeeFirstName;
            employee.EmployeeLastName = model.EmployeeLastName;
            var contactDetail = employee.EmployeeContactDetails.FirstOrDefault();
            if (contactDetail != null)
            {
                contactDetail.PersonalEmailId = model.Email;
                contactDetail.PrimaryMobileNo = model.PrimaryMobileNo;
            }
            var address = employee.AddressDetailes.FirstOrDefault();
            if (address != null)
            {
                address.AddressLine = model.AddressLine;
                address.PinCode = model.PinCode;
                address.CityId = model.CityId;
                address.StateId = model.StateId;
                address.CountryId = model.CountryId;
            }
            var employeepersonal = employee.EmployeePersonalDetails.FirstOrDefault();
            if (employeepersonal != null)
            {
                employeepersonal.EmployeePhoto = model.EmployeePhoto;

            }

            return await _employeeSelfService_DL.UpdateEmployee(employee);
        }



        public async Task<bool> UpdateEmployeeFamilyDetails(EmployeeFamilyUpdatedDTO model)
        {
            var employee = await _employeeSelfService_DL.GetEmployeeById(model.EmployeeId);
            if (employee == null)
            {
                return false;
            }

            var familyDetail = employee.EmployeeFamilyDetails
                .FirstOrDefault(f => f.EmployeeFamilyId == model.employeefamilyid);
            if (familyDetail != null)
            {
                familyDetail.MemberName = model.MemberName;
                familyDetail.MemberRelation = model.MemberRelation;

                var familyContact = familyDetail.EmployeeContactDetailsFamilies
                    .FirstOrDefault(fc => fc.Id == model.employeefamilcontactid);

                if (familyContact != null)
                {
                    familyContact.PersonalEmailId = model.MemberEmailId;
                    familyContact.PrimaryMobileNo = model.MemberPhoneNo;
                }
            }
            else
            {
                return false;
            }

            return await _employeeSelfService_DL.UpdateEmployee(employee);
        }




        public async Task<SalaryFieldResponseDto> GetLastSalaryWithDeductionsAsync(Guid employeeId)
        {
            var salary = await _employeeSelfService_DL.GetLastSalaryByEmployeeIdAsync(employeeId);
            if (salary == null) return null;

            var dto = _mapper.Map<SalaryFieldResponseDto>(salary);

            var deductionDetails = await _employeeSelfService_DL.GetDeductionDetailsBySalaryIdAsync(salary.SalaryID);
            dto.SalaryDetailFieldDtos = _mapper.Map<List<SalaryDetailFieldDto>>(deductionDetails);

            return dto;
        }


        public async Task<SalarySummaryDto> GetSalarySummaryAsync(Guid employeeId, Guid utilityFinancialYearId)
        {
            var startYearString = await _employeeSelfService_DL.GetStartFinancialYearAsync(utilityFinancialYearId);

            if (string.IsNullOrWhiteSpace(startYearString) || !startYearString.Contains('-'))
                return null;

            var parts = startYearString.Split('-');
            if (parts.Length != 2 || !int.TryParse(parts[0], out int startYear) || !int.TryParse(parts[1], out int startMonth))
                return null;

            // Create a DateTime to use as a filter from the start of that month
            var startDate = new DateTime(startYear, startMonth, 1);

            var salaries = await _employeeSelfService_DL.GetSalariesForEmployeeFromDateAsync(employeeId, startDate);

            var result = new SalarySummaryDto
            {
                TotalGrossSalary = salaries.Sum(s => s.MonthlySalaryAmount ?? 0),
                TotalDeductions = salaries.Sum(s => s.MonthlySalaryDeduction ?? 0),
                TotalNetSalary = salaries.Sum(s => s.MonthlySalaryNetAmount ?? 0),

            };

            return result;
        }


        //public async Task<SalarySummaryDto> GetSalarySummaryAsync(Guid employeeId, Guid utilityFinancialYearId)
        //{
        //    var startYearString = await _employeeSelfService_DL.GetStartFinancialYearAsync(utilityFinancialYearId);

        //    if (string.IsNullOrWhiteSpace(startYearString) ||
        //        !DateTime.TryParseExact(startYearString, "dd-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate))
        //    {
        //        return null;
        //    }

        //    var salaries = await _employeeSelfService_DL.GetSalariesForEmployeeFromDateAsync(employeeId, startDate);

        //    var result = new SalarySummaryDto
        //    {
        //        TotalGrossSalary = salaries.Sum(s => s.MonthlySalaryAmount ?? 0),
        //        TotalDeductions = salaries.Sum(s => s.MonthlySalaryDeduction ?? 0),
        //        TotalNetSalary = salaries.Sum(s => s.MonthlySalaryNetAmount ?? 0)
        //    };

        //    return result;
        //}



        public async Task<EmployeeCtc> GetSalaryBreakupAsync(Guid employeeId)
        {
            var ctc = await _employeeSelfService_DL.GetActiveEmployeeCtcAsync(employeeId);

            if (ctc == null)
                return null;

            // Optional: remove inactive CTC details
            ctc.EmployeeCtcDetails = ctc.EmployeeCtcDetails
                .Where(d => d.Status == 1)
                .ToList();

            return ctc;
        }




    }
}
