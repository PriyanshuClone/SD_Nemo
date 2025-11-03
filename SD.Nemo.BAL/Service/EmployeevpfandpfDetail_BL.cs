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
    public class EmployeevpfandpfDetail_BL : IEmployeevpfandpfDetail_BL
    {

        private readonly IEmployeevpfandpfDetail_DL _EmployeevpfandpfDetail_DL;
        private readonly IMapper _mapper;


        public EmployeevpfandpfDetail_BL(IEmployeevpfandpfDetail_DL EmployeevpfandpfDetail_DL, IMapper mapper)
        {
            _EmployeevpfandpfDetail_DL = EmployeevpfandpfDetail_DL;
            _mapper = mapper;
        }

        public async Task<EmployeeVpfDetailResponse> CreateEmployeeVpfDetail(EmployeeVpfDetailDto obj_EmployeeVpfDetailDto)
        {
            var employeeVpfDetail = _mapper.Map<EmployeeVpfDetail>(obj_EmployeeVpfDetailDto);
            var result = await _EmployeevpfandpfDetail_DL.CreateEmployeeVpfDetail(employeeVpfDetail);
            EmployeeVpfDetailResponse employeeVpfDetailResponse = new EmployeeVpfDetailResponse();
            if (result != null)
            {
                employeeVpfDetailResponse.IsSuccessfulEmployeeVpfDetail = true;
            }
            else
            {
                employeeVpfDetailResponse.Errors = new List<string>();
            }
            return employeeVpfDetailResponse;

        }

        public List<EmployeeVpfDetailDto> EmployeeVpfDetailList()
        {
            List<EmployeeVpfDetail> EmployeeVpfDetailfromdb = _EmployeevpfandpfDetail_DL.EmployeeVpfDetailList();
            List<EmployeeVpfDetailDto> employeeVpfDetailDtos = _mapper.Map<List<EmployeeVpfDetailDto>>(EmployeeVpfDetailfromdb);
            return employeeVpfDetailDtos;
        }


        public List<EmployeeVpfDetailDto> EmployeeVpfDetailListbyEmployeeId(Guid EmployeeId)
        {
            List<EmployeeVpfDetail> EmployeeVpfDetailFromdb = _EmployeevpfandpfDetail_DL.EmployeeVpfDetailListbyEmployeeId(EmployeeId);
            List<EmployeeVpfDetailDto> employeeVpfDetailDtos = _mapper.Map<List<EmployeeVpfDetailDto>>(EmployeeVpfDetailFromdb);
            return employeeVpfDetailDtos;
        }


        public async Task<EmployeeVpfDetailDto> EmployeeVpfDetailById(Guid guidEmployeeVpfDetailId)
        {
            var employeeVpfDetailDtorequest = await _EmployeevpfandpfDetail_DL.EmployeeVpfDetailById(guidEmployeeVpfDetailId);
            EmployeeVpfDetailDto employeeVpfDetailDto = _mapper.Map<EmployeeVpfDetailDto>(employeeVpfDetailDtorequest);
            return employeeVpfDetailDto;
        }

        public async Task<EmployeeVpfDetailResponse> EmployeeVpfDetailUpdate(EmployeeVpfDetailDto employeeVpfDetailDto)
        {
            EmployeeVpfDetail employeeVpfDetail = _mapper.Map<EmployeeVpfDetail>(employeeVpfDetailDto);

            var result = await _EmployeevpfandpfDetail_DL.EmployeeVpfDetailUpdate(employeeVpfDetail);
            EmployeeVpfDetailResponse employeeVpfDetailResponse = new EmployeeVpfDetailResponse();
            if (result != null)
            {
                employeeVpfDetailResponse.IsSuccessfulEmployeeVpfDetail = true;
            }
            else
            {
                employeeVpfDetailResponse.Errors = new List<string>();
            }
            return employeeVpfDetailResponse;
        }

        public async Task<bool> DeleteEmployeeVpfDetail(Guid guidEmployeeVpfDetailId)
        {
            var EmployeeVpfDetailToDelet = await _EmployeevpfandpfDetail_DL.DeleteEmployeeVpfDetail(guidEmployeeVpfDetailId);
            return EmployeeVpfDetailToDelet != null;

         
        }



        //EmployeePfDetailDto.......x.............................x............................x.........................x...........................x

        public async Task<EmployeePfDetailResponse> CreateEmployeePfDetail(EmployeePfDetailDto obj_EmployeePfDetailDto)
        {
            var employeePfDetail = _mapper.Map<EmployeePfDetail>(obj_EmployeePfDetailDto);
            var result = await _EmployeevpfandpfDetail_DL.CreateEmployeePfDetail (employeePfDetail);
            EmployeePfDetailResponse employeePfDetailResponse = new EmployeePfDetailResponse();
            if (result != null)
            {
                employeePfDetailResponse.IsSuccessfulEmployeePfDetail = true;
            }
            else
            {
                employeePfDetailResponse.Errors = new List<string>();
            }
            return employeePfDetailResponse;

        }

        public List<EmployeePfDetailDto> EmployeePfDetailList()
        {
            List<EmployeePfDetail> EmployeePfDetailfromdb = _EmployeevpfandpfDetail_DL.EmployeePfDetailList();
            List<EmployeePfDetailDto> employeePfDetailDtos = _mapper.Map<List<EmployeePfDetailDto>>(EmployeePfDetailfromdb);
            return employeePfDetailDtos;
        }


        public List<EmployeePfDetailDto> EmployeePfDetailListbyEmployeeId(Guid EmployeeId)
        {
            List<EmployeePfDetail> EmployeePfDetailFromdb = _EmployeevpfandpfDetail_DL.EmployeePfDetailListbyEmployeeId(EmployeeId);
            List<EmployeePfDetailDto> employeePfDetailDtos = _mapper.Map<List<EmployeePfDetailDto>>(EmployeePfDetailFromdb);
            return employeePfDetailDtos;
        }


         public async Task<List<Audit_Employeevpfdetail>> GetAudit_EmployeevpfdetailAsync()
          {
            var data = await _EmployeevpfandpfDetail_DL.GetAudit_EmployeevpfdetailAsync();
            return data; 
          }


        public async Task<List<Audit_Employeepfdetail>> GetAudit_EmployeepfdetailAsync()
        {
            var data = await _EmployeevpfandpfDetail_DL.GetAudit_EmployeepfdetailAsync();
            return data;
        }


        public async  Task<List<Audit_Employeepfdetail>> GetAudit_Audit_EmployeepfdetailIdAsync(Guid id)
        {
            var data = await _EmployeevpfandpfDetail_DL.GetAudit_Audit_EmployeepfdetailIdAsync(id);
            return data;
              
        }



       public async  Task<List<Audit_EmployeeEsiDetail>> GetAudit_EmployeeEsiDetailAsyncIdAsync(Guid id)
        {
            var data = await _EmployeevpfandpfDetail_DL.GetAudit_EmployeeEsiDetailAsyncIdAsync(id);
            return data;
        }

        public async Task<List<Audit_Employeevpfdetail>> GetAudit_Audit_EmployeevpfdetailIdAsync(Guid id)
        {
            var data = await _EmployeevpfandpfDetail_DL.GetAudit_Audit_EmployeevpfdetailIdAsync(id);
            return data;
        }

        public async Task<EmployeePfDetailDto> EmployeePfDetailById(Guid guidEmployeeVpfDetailId)
        {
            var employeePfDetailDtorequest = await _EmployeevpfandpfDetail_DL.EmployeePfDetailById(guidEmployeeVpfDetailId);
            EmployeePfDetailDto employeePfDetailDto = _mapper.Map<EmployeePfDetailDto>(employeePfDetailDtorequest);
            return employeePfDetailDto;
        }

        public async Task<EmployeePfDetailResponse> EmployeePfDetailUpdate(EmployeePfDetailDto employeePfDetailDto)
        {
            EmployeePfDetail employeePfDetail = _mapper.Map<EmployeePfDetail>(employeePfDetailDto);

            var result = await _EmployeevpfandpfDetail_DL.EmployeePfDetailUpdate(employeePfDetail);
            EmployeePfDetailResponse employeePfDetailResponse = new EmployeePfDetailResponse();
            if (result != null)
            {
                employeePfDetailResponse.IsSuccessfulEmployeePfDetail = true;
            }
            else
            {
                employeePfDetailResponse.Errors = new List<string>();
            }
            return employeePfDetailResponse;
        }

        public async Task<bool> DeleteEmployeePfDetail(Guid guidEmployeeVpfDetailId)
        {
            var EmployeePfDetailToDelet = await _EmployeevpfandpfDetail_DL.DeleteEmployeePfDetail(guidEmployeeVpfDetailId);
            return EmployeePfDetailToDelet != null;


        }



    }
}
