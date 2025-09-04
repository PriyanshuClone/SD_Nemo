using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Data;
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
    public class EmployeeCommon_BL : IEmployeeCommon_BL
    {

        private readonly IEmployeeService_DL _EmployeeService_DL;
        private readonly IAccountService_DL _accountService_DL;
        private readonly UserManager<Employee> _userManager;
        private readonly ITenantProvider _tenantProvider;
        //private readonly IPayHeadTemplate_DL _PayHeadTemplate_DL;
        //private readonly IPayHeadTemplateDetail_DL _PayHeadTemplateDetail_DL;
        private readonly IMapper _mapper;


        public EmployeeCommon_BL(IEmployeeService_DL EmployeeService_DL, IAccountService_DL accountService_DL, UserManager<Employee> userManager, ITenantProvider tenantProvider, IMapper mapper)
        {
            _EmployeeService_DL = EmployeeService_DL;
            _accountService_DL = accountService_DL; 
            _userManager = userManager;
            _tenantProvider = tenantProvider;
            _mapper = mapper;
           
        }

        public async Task<EmployeeCommonResponse> CreateEmployeeCommon(EmployeeUploadDto obj_EmployeeCommonDto)
        {
            var employeeBasicDetail = _mapper.Map<EmployeeBasicDetail>(obj_EmployeeCommonDto);
            var employeePersonalDetail = _mapper.Map<EmployeePersonalDetail>(obj_EmployeeCommonDto);


            var results = await _EmployeeService_DL.CreateEmployeeCommon(employeeBasicDetail);
            employeePersonalDetail.EmployeeId = results.EmployeeId;
            var result = await _EmployeeService_DL.CreateEmployeeCommon(employeePersonalDetail);


            EmployeeCommonResponse employeeCommonResponse = new EmployeeCommonResponse();
            if (results != null || result != null )
            {
                employeeCommonResponse.IsSuccessfulEmployeeCommon = true;
            }
            else
            {
                employeeCommonResponse.Errors = new List<string>();
            }
            return employeeCommonResponse;

        }




        public List<EmployeePersonalDetailFieldDto> EmployeeBasicDetailAndPersonalList()
        {
            List<EmployeePersonalDetail> EmployeePersonalfromdb = _EmployeeService_DL.EmployeeBasicDetailAndPersonalList();
            List<EmployeePersonalDetailFieldDto> employeePersonalDetailFieldDtos = _mapper.Map<List<EmployeePersonalDetailFieldDto>>(EmployeePersonalfromdb);
            return employeePersonalDetailFieldDtos;
        }


        public async Task<List<EmployeeCommonDto>> PostEmployeeBulkInsertion(List<EmployeeCommonDto> employeeList)
        {
            List<EmployeeCommonDto> createdEmployees = new List<EmployeeCommonDto>();
            var tenantSchema = _tenantProvider.GetCurrentTenantSchema();
            // 🔹 Step 1: Collect unique values
            var deptNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.DepartmentName))
                                        .Select(e => e.DepartmentName!.Trim())
                                        .Distinct().ToList();

            var desgNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.DesignationName))
                                        .Select(e => e.DesignationName!.Trim())
                                        .Distinct().ToList();

            var wageNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.MinimumWagesCategoryName))
                                        .Select(e => e.MinimumWagesCategoryName!.Trim())
                                        .Distinct().ToList();

            // 🔹 Step 2: Resolve IDs from DAL
            var deptDict = await _EmployeeService_DL.ResolveAndCreateDepartments(deptNames);
            var desgDict = await _EmployeeService_DL.ResolveAndCreateDesignations(desgNames);
            var wageDict = await _EmployeeService_DL.ResolveAndCreateMinimumWages(wageNames);

            // 🔹 Step 3: Process each employee
            foreach (var emp in employeeList)
            {
                var employeeBasicDetail = _mapper.Map<EmployeeBasicDetail>(emp);
                var employeePersonalDetail = _mapper.Map<EmployeePersonalDetail>(emp);

                // assign resolved IDs
                if (!string.IsNullOrWhiteSpace(emp.DepartmentName))
                    employeeBasicDetail.DepartmentId = deptDict[emp.DepartmentName.Trim()];

                if (!string.IsNullOrWhiteSpace(emp.DesignationName))
                    employeeBasicDetail.DesignationId = desgDict[emp.DesignationName.Trim()];

                if (!string.IsNullOrWhiteSpace(emp.MinimumWagesCategoryName) &&
                    wageDict.ContainsKey(emp.MinimumWagesCategoryName.Trim()))
                {
                    employeeBasicDetail.MinimumWagesCategoryId = wageDict[emp.MinimumWagesCategoryName.Trim()];
                }

                // =======================
                // keep ALL your mappings
                // =======================

                if (emp.EmployeeBankDetails != null && emp.EmployeeBankDetails.Any())
                    employeeBasicDetail.EmployeeBankDetails = _mapper.Map<List<EmployeeBankDetail>>(emp.EmployeeBankDetails);

                if (emp.EmployeeStatutoryIdentityNos != null && emp.EmployeeStatutoryIdentityNos.Any())
                    employeeBasicDetail.EmployeeStatutoryIdentityNo = _mapper.Map<List<EmployeeStatutoryIdentityNo>>(emp.EmployeeStatutoryIdentityNos);

                if (emp.FamilyDetails != null && emp.FamilyDetails.Any())
                {
                    var families = _mapper.Map<List<EmployeeFamilyDetail>>(emp.FamilyDetails);
                    employeeBasicDetail.EmployeeFamilyDetails = families;
                }

                if (emp.EmployeeIdentificationProof != null && emp.EmployeeIdentificationProof.Any())
                {
                    var ids = _mapper.Map<List<EmployeeIdentificationProof>>(emp.EmployeeIdentificationProof);
                    employeeBasicDetail.EmployeeIdentificationProofs = ids;
                }

                if (emp.itPreviousEmploymentDtos != null && emp.itPreviousEmploymentDtos.Any())
                {
                    var prevEmp = _mapper.Map<List<ItPreviousEmployment>>(emp.itPreviousEmploymentDtos);
                    employeeBasicDetail.ItPreviousEmployments = prevEmp;
                }

                if (emp.Employeepfdetail != null && emp.Employeepfdetail.Any())
                {
                    var pfList = _mapper.Map<List<EmployeePfDetail>>(emp.Employeepfdetail);
                    employeeBasicDetail.EmployeePfDetails = pfList;
                }

                if (emp.employeeVpfDetailDtos != null && emp.employeeVpfDetailDtos.Any())
                {
                    var vpfList = _mapper.Map<List<EmployeeVpfDetail>>(emp.employeeVpfDetailDtos);
                    employeeBasicDetail.EmployeeVpfDetails = vpfList;
                }

                if (emp.employeeEsiDetailRequestDtos != null && emp.employeeEsiDetailRequestDtos.Any())
                {
                    var esiList = _mapper.Map<List<EmployeeEsiDetail>>(emp.employeeEsiDetailRequestDtos);
                    employeeBasicDetail.EmployeeEsiDetails = esiList;
                }

                if (emp.pfPreviousEmployeeDetailDtos != null && emp.pfPreviousEmployeeDetailDtos.Any())
                {
                    var prevPfList = _mapper.Map<List<PfPreviousEmployeeDetail>>(emp.pfPreviousEmployeeDetailDtos);
                    employeeBasicDetail.PfPreviousEmployeeDetails = prevPfList;
                }

                if (emp.employeeNomineeDtos != null && emp.employeeNomineeDtos.Any())
                {
                    var nomineeList = _mapper.Map<List<EmployeeNominee>>(emp.employeeNomineeDtos);
                    employeeBasicDetail.EmployeeNomineeDetails = nomineeList;
                }

                // 🔹 save employee basic
                var results = await _EmployeeService_DL.CreateEmployeeCommon(employeeBasicDetail);

                // 🔹 save employee personal
                employeePersonalDetail.EmployeeId = results.EmployeeId;
                await _EmployeeService_DL.CreateEmployeeCommon(employeePersonalDetail);

                // C. Insert dbo.Employees (Identity)
                Employee identityEmployee = null;
                if (emp.Employees != null && emp.Employees.Any())
                {
                    var firstContact = emp.Employees.First();
                    var existingIdentity = await _userManager.FindByEmailAsync(firstContact.Email);

                    if (existingIdentity == null)
                    {
                        identityEmployee = new Employee
                        {
                            UserName = firstContact.Email,
                            Email = firstContact.Email,
                            NormalizedUserName = firstContact.Email.ToUpperInvariant(),
                            NormalizedEmail = firstContact.Email.ToUpperInvariant(),
                            EmailConfirmed = true,
                            FirstName = emp.EmployeeFirstName,
                            LastName = emp.EmployeeLastName,
                            TenantSchema = tenantSchema,
                            SecurityStamp = Guid.NewGuid().ToString()
                        };

                        var result = await _userManager.CreateAsync(identityEmployee, "Nemo@123");
                        if (!result.Succeeded)
                            throw new Exception("Identity insert failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                    else
                    {
                        identityEmployee = existingIdentity;
                    }
                }


                // Step 3: Create EmployeeContactDetails (if any)
                if (emp.Employees != null && emp.Employees.Any())
                {
                    var contacts = _mapper.Map<List<EmployeeContactDetail>>(emp.Employees);

                    foreach (var c in contacts)
                    {
                        c.EmployeeId = results.EmployeeId;    // ✅ must match EmployeeBasicDetail.EmployeeId
                        
                    }

                    await _EmployeeService_DL.CreateEmployeeContacts(contacts);
                }

                // 🔹 return updated DTO
                emp.EmployeeId = results.EmployeeId;
                emp.DepartmentId = employeeBasicDetail.DepartmentId;
                emp.DesignationId = employeeBasicDetail.DesignationId;
                emp.MinimumWagesCategoryId = employeeBasicDetail.MinimumWagesCategoryId;

                createdEmployees.Add(emp);
            }

            return createdEmployees;
        }




        public async Task<List<EmployeedataDto>> GetAllEmployeeReportsAsync(Guid? companyBranchId = null)
        {
            return await _EmployeeService_DL.GetAllEmployeeReportsAsync(companyBranchId);
        }


        public async Task<List<EmployeeSelectResponseDto>> GetAllEmployeeBankAndStatutoryAsync()
        {
            return await _EmployeeService_DL.GetAllEmployeeBankAndStatutoryAsync();
        }


        public async Task<List<string>> GetEmployeeColumnNamesAsync()
        {
            return await _EmployeeService_DL.GetAllEmployeeColumnNamesAsync();
        }










        public async Task<EmployeeContactDetailResponseDto> CreateEmployeeContactDetail(EmployeeContactDetailDto obj_EmployeeContactDetailDto)
        {
            var tblEmployeeContactDetail = _mapper.Map<EmployeeContactDetail>(obj_EmployeeContactDetailDto);
            var result = await _EmployeeService_DL.CreateEmployeeContactDetail(tblEmployeeContactDetail);
            EmployeeContactDetailResponseDto employeeContactDetailResponseDto = new EmployeeContactDetailResponseDto();
            if (result != null)
            {
                employeeContactDetailResponseDto.IsSuccessfulEmployeeContactDetail = true;
            }
            else
            {
                employeeContactDetailResponseDto.Errors = new List<string>();
            }
            return employeeContactDetailResponseDto;
        }



    }
}
