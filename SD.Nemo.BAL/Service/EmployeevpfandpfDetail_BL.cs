using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.IRepositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class EmployeevpfandpfDetail_BL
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

    }
}
