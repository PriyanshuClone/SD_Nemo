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
            EmployeeSelfDTO employeeDTO = new EmployeeSelfDTO
            {
                employeeId = employeeEntity.EmployeeId,
                EmployeeFirstName = employeeEntity.EmployeeFirstName,
                EmployeeLastName = employeeEntity.EmployeeLastName,
                EmployeeContactDetailsId = employeeEntity.EmployeeContactDetails.Select(c => c.EmployeeContactDetailsId).FirstOrDefault(),
                Email = employeeEntity.EmployeeContactDetails.Select(c => c.PersonalEmailId).FirstOrDefault(),
                PrimaryMobileNo = employeeEntity.EmployeeContactDetails.Select(c => c.PrimaryMobileNo).FirstOrDefault(),

                AddressId = employeeEntity.AddressDetailes.Select(c => c.Id).FirstOrDefault(),
                AddressLine = employeeEntity.AddressDetailes.Select(c => c.AddressLine).FirstOrDefault(),
                PinCode = employeeEntity.AddressDetailes.Select(c => c.PinCode).FirstOrDefault(),

                CountryId = employeeEntity.AddressDetailes.Select(c => c.CountryId).FirstOrDefault(),
                Country = employeeEntity.AddressDetailes.Select(c => c.Country != null ? c.Country.LocationName : null).FirstOrDefault(),

                StateId = employeeEntity.AddressDetailes.Select(c => c.StateId).FirstOrDefault(),
                State = employeeEntity.AddressDetailes.Select(c => c.State != null ? c.State.LocationName : null).FirstOrDefault(),

                CityId = employeeEntity.AddressDetailes.Select(c => c.CityId).FirstOrDefault(),
                City = employeeEntity.AddressDetailes.Select(c => c.City != null ? c.City.LocationName : null).FirstOrDefault(),


                EmployeeFamilyId = employeeEntity.EmployeeFamilyDetails.Select(c => c.EmployeeFamilyId).FirstOrDefault(),
                MemberName = employeeEntity.EmployeeFamilyDetails.Select(c => c.MemberName).FirstOrDefault(),
                MemberRelation = employeeEntity.EmployeeFamilyDetails.Select(c => c.MemberRelation).FirstOrDefault(),

                contctfamilyId = employeeEntity.EmployeeFamilyDetails.SelectMany(f => f.EmployeeContactDetailsFamilies).Select(c => c.Id).FirstOrDefault(),

                MemberEmailId = employeeEntity.EmployeeFamilyDetails.SelectMany(f => f.EmployeeContactDetailsFamilies).Select(c => c.PersonalEmailId).FirstOrDefault(),
                MemberPhoneNo = employeeEntity.EmployeeFamilyDetails.SelectMany(f => f.EmployeeContactDetailsFamilies).Select(c => c.PrimaryMobileNo).FirstOrDefault(),


                EmployeePersonalDetailsId = employeeEntity.EmployeePersonalDetails.Select(c => c.EmployeePersonalDetailsId).FirstOrDefault(),
                EmployeePhoto = employeeEntity.EmployeePersonalDetails.Select(c => c.EmployeePhoto).FirstOrDefault(),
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


    }
}
