using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class PayRoll_BL : IPayRoll_BL
    {
        public readonly IPayRoll_DL _payroll_DL;
        public readonly IMapper _mapper;

        public PayRoll_BL(IPayRoll_DL payroll_DL, IMapper mapper)
        {
            _payroll_DL = payroll_DL;
            _mapper = mapper;
        }

        //EmployeeEsiDetail

        public async Task<EmployeeEsiDetailResponseDto> CreateEmployeeEsiDetail(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail)
        {
            var tblEmployeeEsiDetail = _mapper.Map<EmployeeEsiDetail>(UserForEmployeeEsiDetail);
            var result = await _payroll_DL.CreateEmployeeEsiDetail(tblEmployeeEsiDetail);
            EmployeeEsiDetailResponseDto employeeEsiDetailResponseDto = new EmployeeEsiDetailResponseDto();
            if (result != null)
            {
                employeeEsiDetailResponseDto.IsSuccessfulEmployeeEsiDetail = true;
            }
            else
            {
                employeeEsiDetailResponseDto.Errors = new List<string>();
            }
            return employeeEsiDetailResponseDto;
        }

        public List<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsList()
        {
            List<EmployeeEsiDetail> Employeefromdb = _payroll_DL.EmployeeEsiDetailsList();
            List<EmployeeEsiDetailRequestDto> employeeEsiDetailRequestDto = _mapper.Map<List<EmployeeEsiDetailRequestDto>>(Employeefromdb);
            return employeeEsiDetailRequestDto;
        }

        public async Task<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsById(Guid GuidEmployeeEsiDetailId)
        {
            var employeerequest = await _payroll_DL.EmployeeEsiDetailsById(GuidEmployeeEsiDetailId);
            EmployeeEsiDetailRequestDto employeeEsiDetailRequestDto = _mapper.Map<EmployeeEsiDetailRequestDto>(employeerequest);
            return employeeEsiDetailRequestDto;
        }

        public async Task<EmployeeEsiDetailResponseDto> EmployeeEsiDetailUpdate(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail)
        {
            EmployeeEsiDetail tblEmployeeEsiDetail = _mapper.Map<EmployeeEsiDetail>(UserForEmployeeEsiDetail);

            var result = await _payroll_DL.EmployeeEsiDetailUpdate(tblEmployeeEsiDetail);
            EmployeeEsiDetailResponseDto employeeEsiDetailResponseDto = new EmployeeEsiDetailResponseDto();
            if (result != null)
            {
                employeeEsiDetailResponseDto.IsSuccessfulEmployeeEsiDetail = true;
            }
            else
            {
                employeeEsiDetailResponseDto.Errors = new List<string>();
            }
            return employeeEsiDetailResponseDto;
        }

        public async Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailId)
        {
            var EmployeeToDelete = await _payroll_DL.DeleteEmployeeEsiDetail(GuidEmployeeEsiDetailId);
            return EmployeeToDelete != null;
        }

        //EmployeeCtc

        public async Task<EmployeeCtcResponseDto> CreateEmployeeCtc(EmployeeCtcRequestDto UserForEmployeeCtc)
        {
            var tblEmployeeCtc = _mapper.Map<EmployeeCtc>(UserForEmployeeCtc);
            var result = await _payroll_DL.CreateEmployeeCtc(tblEmployeeCtc);
            EmployeeCtcResponseDto employeeCtcResponseDto = new EmployeeCtcResponseDto();
            if (result != null)
            {
                employeeCtcResponseDto.IsSuccessfulEmployeeCtc = true;
            }
            else
            {
                employeeCtcResponseDto.Errors = new List<string>();
            }
            return employeeCtcResponseDto;
        }

        public List<EmployeeCtcRequestDto> EmployeeCtcList()
        {
            List<EmployeeCtc> Employeefromdb = _payroll_DL.EmployeeCtcList();
            List<EmployeeCtcRequestDto> employeeCtcRequestDto = _mapper.Map<List<EmployeeCtcRequestDto>>(Employeefromdb);
            return employeeCtcRequestDto;
        }

        public async Task<EmployeeCtcRequestDto> EmployeeCtcById(Guid GuidEmployeeId)
        {
            var employeerequest = await _payroll_DL.EmployeeCtcById(GuidEmployeeId);
            EmployeeCtcRequestDto employeeCtcRequestDto = _mapper.Map<EmployeeCtcRequestDto>(employeerequest);
            return employeeCtcRequestDto;
        }

        public async Task<EmployeeCtcResponseDto> EmployeeCtcUpdate(EmployeeCtcRequestDto UserForEmployee)
        {
            EmployeeCtc tblEmployeeCtc = _mapper.Map<EmployeeCtc>(UserForEmployee);

            var result = await _payroll_DL.EmployeeCtcUpdate(tblEmployeeCtc);
            EmployeeCtcResponseDto employeeCtcResponseDto = new EmployeeCtcResponseDto();
            if (result != null)
            {
                employeeCtcResponseDto.IsSuccessfulEmployeeCtc = true;
            }
            else
            {
                employeeCtcResponseDto.Errors = new List<string>();
            }
            return employeeCtcResponseDto;
        }

        public async Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeId)
        {
            var EmployeeToDelete = await _payroll_DL.DeleteEmployeeCtc(GuidEmployeeId);
            return EmployeeToDelete != null;
        }


        // EmployeeCtcDetail

        public async Task<EmployeeCtcDetailResponseDto> CreateEmployeeCtcDetail(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail)
        {
            var tblEmployeeCtcDetail = _mapper.Map<EmployeeCtcDetail>(UserForEmployeeCtcDetail);
            var result = await _payroll_DL.CreateEmployeeCtcDetail(tblEmployeeCtcDetail);
            EmployeeCtcDetailResponseDto employeeCtcDetailResponseDto = new EmployeeCtcDetailResponseDto();
            if (result != null)
            {
                employeeCtcDetailResponseDto.IsSuccessfulEmployeeCtcDetail = true;
            }
            else
            {
                employeeCtcDetailResponseDto.Errors = new List<string>();
            }
            return employeeCtcDetailResponseDto;
        }

        public List<EmployeeCtcDetailRequestDto> EmployeeCtcDetailList()
        {
            List<EmployeeCtcDetail> Employeefromdb = _payroll_DL.EmployeeCtcDetailList();
            List<EmployeeCtcDetailRequestDto> employeeCtcDetailRequestDto = _mapper.Map<List<EmployeeCtcDetailRequestDto>>(Employeefromdb);
            return employeeCtcDetailRequestDto;
        }

        public async Task<EmployeeCtcDetailFeildResponseDto> EmployeeCtcDetailById(Guid GuidEmployeeId)
        {
            var employeerequest = await _payroll_DL.EmployeeCtcDetailById(GuidEmployeeId);
            EmployeeCtcDetailFeildResponseDto employeeCtcDetailFeildResponseDto = _mapper.Map<EmployeeCtcDetailFeildResponseDto>(employeerequest);
            return employeeCtcDetailFeildResponseDto;
        }

        public async Task<EmployeeCtcDetailResponseDto> EmployeeCtcDetailUpdate(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail)
        {
            EmployeeCtcDetail tblEmployeeCtcDetail = _mapper.Map<EmployeeCtcDetail>(UserForEmployeeCtcDetail);

            var result = await _payroll_DL.EmployeeCtcDetailUpdate(tblEmployeeCtcDetail);
            EmployeeCtcDetailResponseDto employeeCtcDetailResponseDto = new EmployeeCtcDetailResponseDto();
            if (result != null)
            {
                employeeCtcDetailResponseDto.IsSuccessfulEmployeeCtcDetail = true;
            }
            else
            {
                employeeCtcDetailResponseDto.Errors = new List<string>();
            }
            return employeeCtcDetailResponseDto;
        }


        public async Task<bool> DeleteEmployeeCtcDetail(Guid GuidEmployeeId)
        {
            var EmployeeToDelete = await _payroll_DL.DeleteEmployeeCtcDetail(GuidEmployeeId);
            return EmployeeToDelete != null;
        }

        //CtcCommon

        //public async Task<CtcCommonResponseDto> CreateEmployeeCtcCommon(CtcCommon UserForEmployeeCtcDetail)
        //{

        //    var employeeCtcDetail = _mapper.Map<EmployeeCtcDetail>(UserForEmployeeCtcDetail);
        //    var employeeCtc = _mapper.Map<EmployeeCtc>(UserForEmployeeCtcDetail);

        //    //var tblEmployeeCtcDetail1 = "CtcDetailsId:" + UserForEmployeeCtcDetail.CtcDetailsId + "EmployeeCtcId:" + UserForEmployeeCtcDetail.EmployeeCtcId + "PayHeadId:" + UserForEmployeeCtcDetail.PayHeadId + "PayHeadAmount:" + UserForEmployeeCtcDetail.PayHeadAmount + "Status:" + UserForEmployeeCtcDetail.Status;
        //    //CtcCommonResponseDto tblEmployeeCtcDetail2 = "EmployeeCtcId:" + UserForEmployeeCtcDetail.EmployeeCtcId + "PayHeadTemplateId:" + UserForEmployeeCtcDetail.PayHeadTemplateId + "EmployeeId:" + UserForEmployeeCtcDetail.EmployeeId + "EffectiveDate:" + UserForEmployeeCtcDetail.EffectiveDate + "CtcAmount:" + UserForEmployeeCtcDetail.CtcAmount + "Status:" + UserForEmployeeCtcDetail.Status;
        //    var result1 = await _payroll_DL.CreateEmployeeCtcDetail(employeeCtcDetail);
        //    var result2 = await _payroll_DL.CreateEmployeeCtc(employeeCtc);
        //    CtcCommonResponseDto ctcCommonResponseDto = new CtcCommonResponseDto();
        //    if (result1 != null || result2 != null)
        //    {

        //        ctcCommonResponseDto.IsSuccessfulEmployeeCtcDetail = true;

        //    }
        //    else
        //    {
        //        ctcCommonResponseDto.Errors = new List<string>();
        //    }
        //    return ctcCommonResponseDto;
        //}

        //public List<EmployeeCtcDetailRequestDto> EmployeeCtcDetailList()
        //{
        //    List<EmployeeCtcDetail> Employeefromdb = _payroll_DL.EmployeeCtcDetailList();
        //    List<EmployeeCtcDetailRequestDto> employeeCtcDetailRequestDto = _mapper.Map<List<EmployeeCtcDetailRequestDto>>(Employeefromdb);
        //    return employeeCtcDetailRequestDto;
        //}

        //public async Task<EmployeeCtcDetailFeildResponseDto> EmployeeCtcDetailById(Guid GuidEmployeeId)
        //{
        //    var employeerequest = await _payroll_DL.EmployeeCtcDetailById(GuidEmployeeId);
        //    EmployeeCtcDetailFeildResponseDto employeeCtcDetailFeildResponseDto = _mapper.Map<EmployeeCtcDetailFeildResponseDto>(employeerequest);
        //    return employeeCtcDetailFeildResponseDto;
        //}

        //public async Task<EmployeeCtcDetailResponseDto> EmployeeCtcDetailUpdate(EmployeeCtcDetailRequestDto UserForEmployeeCtcDetail)
        //{
        //    EmployeeCtcDetail tblEmployeeCtcDetail = _mapper.Map<EmployeeCtcDetail>(UserForEmployeeCtcDetail);

        //    var result = await _payroll_DL.EmployeeCtcDetailUpdate(tblEmployeeCtcDetail);
        //    EmployeeCtcDetailResponseDto employeeCtcDetailResponseDto = new EmployeeCtcDetailResponseDto();
        //    if (result != null)
        //    {
        //        employeeCtcDetailResponseDto.IsSuccessfulEmployeeCtcDetail = true;
        //    }
        //    else
        //    {
        //        employeeCtcDetailResponseDto.Errors = new List<string>();
        //    }
        //    return employeeCtcDetailResponseDto;
        //}

        //public async Task<bool> DeleteEmployeeCtcDetail(Guid GuidEmployeeId)
        //{
        //    var EmployeeToDelete = await _payroll_DL.DeleteEmployeeCtcDetail(GuidEmployeeId);
        //    return EmployeeToDelete != null;
        //}


        // EmployeeAllowedLeaves


        public async Task<EmployeeAllowedLeavesResponseDto> CreateEmployeeAllowedLeaves(EmployeeAllowedLeavesRequestDto employeeAllowedLeaves)
        {
            var tblEmployeeAllowedLeaves = _mapper.Map<EmployeeAllowedLeaves>(employeeAllowedLeaves);
            var result = await _payroll_DL.CreateEmployeeAllowedLeaves(tblEmployeeAllowedLeaves);
            EmployeeAllowedLeavesResponseDto employeeAllowedLeavesResponseDto = new EmployeeAllowedLeavesResponseDto();
            if (result != null)
            {
                employeeAllowedLeavesResponseDto.IsSuccessfulEmployeeAllowedLeaves = true;
            }
            else
            {
                employeeAllowedLeavesResponseDto.Errors = new List<string>();
            }
            return employeeAllowedLeavesResponseDto;
        }

        public List<EmployeeAllowedLeavesRequestDto> EmployeeAllowedLeavesList()
        {
            List<EmployeeAllowedLeaves> EmployeeAllowedLeavesfromdb = _payroll_DL.EmployeeAllowedLeavesList();
            List<EmployeeAllowedLeavesRequestDto> employeeAllowedLeavesRequestDto = _mapper.Map<List<EmployeeAllowedLeavesRequestDto>>(EmployeeAllowedLeavesfromdb);
            return employeeAllowedLeavesRequestDto;
        }

        public async Task<EmployeeAllowedLeavesRequestDto> EmployeeAllowedLeavesById(Guid employeeAllowedLeavesId)
        {
            var employeeAllowedLeavesrequest = await _payroll_DL.EmployeeAllowedLeavesById(employeeAllowedLeavesId);
            EmployeeAllowedLeavesRequestDto employeeAllowedLeavesRequestDto = _mapper.Map<EmployeeAllowedLeavesRequestDto>(employeeAllowedLeavesrequest);
            return employeeAllowedLeavesRequestDto;
        }

        public async Task<EmployeeAllowedLeavesResponseDto> EmployeeAllowedLeavesUpdate(EmployeeAllowedLeavesRequestDto employeeAllowedLeaves)
        {
            EmployeeAllowedLeaves tblEmployeeAllowedLeaves = _mapper.Map<EmployeeAllowedLeaves>(employeeAllowedLeaves);

            var result = await _payroll_DL.EmployeeAllowedLeavesUpdate(tblEmployeeAllowedLeaves);
            EmployeeAllowedLeavesResponseDto employeeAllowedLeavesResponseDto = new EmployeeAllowedLeavesResponseDto();
            if (result != null)
            {
                employeeAllowedLeavesResponseDto.IsSuccessfulEmployeeAllowedLeaves = true;
            }
            else
            {
                employeeAllowedLeavesResponseDto.Errors = new List<string>();
            }
            return employeeAllowedLeavesResponseDto;
        }

        public async Task<bool> DeleteEmployeeAllowedLeaves(Guid employeeAllowedLeavesId)
        {
            var employeeAllowedLeavesToDelete = await _payroll_DL.DeleteEmployeeAllowedLeaves(employeeAllowedLeavesId);
            return employeeAllowedLeavesToDelete != null;
        }


        // EmployeeLeavesTaken


        public async Task<EmployeeLeavesTakenResponseDto> CreateEmployeeLeavesTaken(EmployeeLeavesTakenRequestDto employeeLeavesTaken)
        {
            var tblEmployeeLeavesTaken = _mapper.Map<EmployeeLeavesTaken>(employeeLeavesTaken);
            var result = await _payroll_DL.CreateEmployeeLeavesTaken(tblEmployeeLeavesTaken);
            EmployeeLeavesTakenResponseDto employeeLeavesTakenResponseDto = new EmployeeLeavesTakenResponseDto();
            if (result != null)
            {
                employeeLeavesTakenResponseDto.IsSuccessfulEmployeeLeavesTaken = true;
            }
            else
            {
                employeeLeavesTakenResponseDto.Errors = new List<string>();
            }
            return employeeLeavesTakenResponseDto;
        }

        public List<EmployeeLeavesTakenRequestDto> EmployeeLeavesTakenList()
        {
            List<EmployeeLeavesTaken> employeeLeavesTakenfromdb = _payroll_DL.EmployeeLeavesTakenList();
            List<EmployeeLeavesTakenRequestDto> employeeLeavesTakenRequestDto = _mapper.Map<List<EmployeeLeavesTakenRequestDto>>(employeeLeavesTakenfromdb);
            return employeeLeavesTakenRequestDto;
        }

        public async Task<EmployeeLeavesTakenRequestDto> EmployeeLeavesTakenById(Guid employeeLeavesTakenId)
        {
            var EmployeeLeavesTakenrequest = await _payroll_DL.EmployeeLeavesTakenById(employeeLeavesTakenId);
            EmployeeLeavesTakenRequestDto employeeLeavesTakenRequestDto = _mapper.Map<EmployeeLeavesTakenRequestDto>(EmployeeLeavesTakenrequest);
            return employeeLeavesTakenRequestDto;
        }

        public async Task<EmployeeLeavesTakenResponseDto> EmployeeLeavesTakenUpdate(EmployeeLeavesTakenRequestDto employeeLeavesTaken)
        {
            EmployeeLeavesTaken tblEmployeeLeavesTaken = _mapper.Map<EmployeeLeavesTaken>(employeeLeavesTaken);

            var result = await _payroll_DL.EmployeeLeavesTakenUpdate(tblEmployeeLeavesTaken);
            EmployeeLeavesTakenResponseDto employeeLeavesTakenResponseDto = new EmployeeLeavesTakenResponseDto();
            if (result != null)
            {
                employeeLeavesTakenResponseDto.IsSuccessfulEmployeeLeavesTaken = true;
            }
            else
            {
                employeeLeavesTakenResponseDto.Errors = new List<string>();
            }
            return employeeLeavesTakenResponseDto;
        }

        public async Task<bool> DeleteEmployeeLeavesTaken(Guid employeeLeavesTakenId)
        {
            var employeeLeavesTakenToDelete = await _payroll_DL.DeleteEmployeeLeavesTaken(employeeLeavesTakenId);
            return employeeLeavesTakenToDelete != null;
        }

    }
}
