using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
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
        //private readonly IPayHeadTemplate_DL _PayHeadTemplate_DL;
        //private readonly IPayHeadTemplateDetail_DL _PayHeadTemplateDetail_DL;
        private readonly IMapper _mapper;


        public EmployeeCommon_BL(IEmployeeService_DL EmployeeService_DL, IMapper mapper)
        {
            _EmployeeService_DL = EmployeeService_DL;
            _mapper = mapper;
           
        }

        public async Task<EmployeeCommonResponse> CreateEmployeeCommon(EmployeeCommonDto obj_EmployeeCommonDto)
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

            foreach (var emp in employeeList)
            {
                var employeeBasicDetail = _mapper.Map<EmployeeBasicDetail>(emp);
                var employeePersonalDetail = _mapper.Map<EmployeePersonalDetail>(emp);

                   employeeBasicDetail.CreatedBy = "Admin";
                   employeeBasicDetail.CreatedDate = DateTime.UtcNow;
                   employeeBasicDetail.ModifiedBy = "System";
                   employeeBasicDetail.ModifiedDate = DateTime.UtcNow;

                if (emp.EmployeeBankDetails != null && emp.EmployeeBankDetails.Any())
                {
                    var bankDetails = _mapper.Map<List<EmployeeBankDetail>>(emp.EmployeeBankDetails);

                    foreach (var bankDetail in bankDetails)
                    {
                        bankDetail.CreatedBy = "Admin";
                        bankDetail.CreatedDate = DateTime.UtcNow;
                        bankDetail.ModifiedBy = "System";
                        bankDetail.ModifiedDate = DateTime.UtcNow;
                    }

                    employeeBasicDetail.EmployeeBankDetails = bankDetails;
                }

                if (emp.EmployeeStatutoryIdentityNos != null && emp.EmployeeStatutoryIdentityNos.Any())
                {
                    var statutoryList = _mapper.Map<List<EmployeeStatutoryIdentityNo>>(emp.EmployeeStatutoryIdentityNos);

                    foreach (var s in statutoryList)
                    {
                        s.CreatedBy = "Admin";
                        s.CreatedDate = DateTime.UtcNow;
                        s.ModifiedDate = DateTime.UtcNow;
                        s.ModifiedBy = "System";
                    }

                    employeeBasicDetail.EmployeeStatutoryIdentityNo = statutoryList;
                }

                if (emp.Employees != null && emp.Employees.Any())
                {
                    var statutoryList = _mapper.Map<List<EmployeeContactDetail>>(emp.Employees);

                    foreach (var s in statutoryList)
                    {
                        s.CreatedBy = "Admin";
                        s.CreatedDate = DateTime.UtcNow;
                        s.ModifiedDate = DateTime.UtcNow;
                        s.ModifiedBy = "System";
                    }

                    employeeBasicDetail.EmployeeContactDetails = statutoryList;
                }

                if (emp.FamilyDetails != null && emp.FamilyDetails.Any())
                {
                    var statutoryList = _mapper.Map<List<EmployeeFamilyDetail>>(emp.FamilyDetails);

                    foreach (var s in statutoryList)
                    {
                        s.CreatedBy = "Admin";
                        s.CreatedDate = DateTime.UtcNow;
                        s.ModifiedDate = DateTime.UtcNow;
                        s.ModifiedBy = "System";
                    }

                    employeeBasicDetail.EmployeeFamilyDetails = statutoryList;
                }


                if (emp.EmployeeIdentificationProof != null && emp.EmployeeIdentificationProof.Any())
                {
                    var statutoryList = _mapper.Map<List<EmployeeIdentificationProof>>(emp.EmployeeIdentificationProof);

                    foreach (var s in statutoryList)
                    {
                        s.CreatedBy = "Admin";
                        s.CreatedDate = DateTime.UtcNow;
                        s.ModifiedDate = DateTime.UtcNow;
                        s.ModifiedBy = "System";
                    }

                    employeeBasicDetail.EmployeeIdentificationProofs = statutoryList;
                }


                if (emp.itPreviousEmploymentDtos != null && emp.itPreviousEmploymentDtos.Any())
                {
                    var statutoryList = _mapper.Map<List<ItPreviousEmployment>>(emp.itPreviousEmploymentDtos);

                    foreach (var s in statutoryList)
                    {
                        s.CreatedBy = "Admin";
                        s.CreatedDate = DateTime.UtcNow;
                        s.ModifiedDate = DateTime.UtcNow;
                        s.ModifiedBy = "System";
                    }

                    employeeBasicDetail.ItPreviousEmployments = statutoryList;
                }


                if (emp.Employeepfdetail != null && emp.Employeepfdetail.Any())
                {
                    var statutoryList = _mapper.Map<List<EmployeePfDetail>>(emp.Employeepfdetail);

                    foreach (var s in statutoryList)
                    {
                        s.CreatedBy = "Admin";
                        s.CreatedDate = DateTime.UtcNow;
                        s.ModifiedDate = DateTime.UtcNow;
                        s.ModifiedBy = "System";
                    }

                    employeeBasicDetail.EmployeePfDetails = statutoryList;
                }

                if (emp.employeeVpfDetailDtos != null && emp.employeeVpfDetailDtos.Any())
                {
                    var statutoryList = _mapper.Map<List<EmployeeVpfDetail>>(emp.employeeVpfDetailDtos);

                    foreach (var s in statutoryList)
                    {
                        s.CreatedBy = "Admin";
                        s.CreatedDate = DateTime.UtcNow;
                        s.ModifiedDate = DateTime.UtcNow;
                        s.ModifiedBy = "System";
                    }

                    employeeBasicDetail.EmployeeVpfDetails = statutoryList;
                }

                if (emp.employeeEsiDetailRequestDtos != null && emp.employeeEsiDetailRequestDtos.Any())
                {
                    var statutoryList = _mapper.Map<List<EmployeeEsiDetail>>(emp.employeeEsiDetailRequestDtos);

                    foreach (var s in statutoryList)
                    {
                        s.CreatedBy = "Admin";
                        s.CreatedDate = DateTime.UtcNow;
                        s.ModifiedDate = DateTime.UtcNow;
                        s.ModifiedBy = "System";
                    }

                    employeeBasicDetail.EmployeeEsiDetails = statutoryList;
                }

                if (emp.pfPreviousEmployeeDetailDtos != null && emp.pfPreviousEmployeeDetailDtos.Any())
                {
                    var statutoryList = _mapper.Map<List<PfPreviousEmployeeDetail>>(emp.pfPreviousEmployeeDetailDtos);

                    foreach (var s in statutoryList)
                    {
                        s.CreatedBy = "Admin";
                        s.CreatedDate = DateTime.UtcNow;
                        s.ModifiedDate = DateTime.UtcNow;
                        s.ModifiedBy = "System";
                    }

                    employeeBasicDetail.PfPreviousEmployeeDetails = statutoryList;
                }

                if (emp.employeeNomineeDtos != null && emp.employeeNomineeDtos.Any())
                {
                    var statutoryList = _mapper.Map<List<EmployeeNominee>>(emp.employeeNomineeDtos);

                    foreach (var s in statutoryList)
                    {
                        s.CreatedBy = "Admin";
                        s.CreatedDate = DateTime.UtcNow;
                        s.ModifiedDate = DateTime.UtcNow;
                        s.ModifiedBy = "System";
                    }

                    employeeBasicDetail.EmployeeNomineeDetails = statutoryList;
                }



                var results = await _EmployeeService_DL.CreateEmployeeCommon(employeeBasicDetail);
                employeePersonalDetail.EmployeeId = results.EmployeeId;
                
                var result = await _EmployeeService_DL.CreateEmployeeCommon(employeePersonalDetail);

                emp.EmployeeId = results.EmployeeId;
                createdEmployees.Add(emp);
            }

            return createdEmployees;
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
