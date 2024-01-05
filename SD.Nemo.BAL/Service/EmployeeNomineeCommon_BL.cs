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
    public class EmployeeNomineeCommon_BL : IEmployeeNomineeCommon_BL
    {
        private readonly IEmployeeNominee_DL _EmployeeNominee_DL;
        private readonly IEmployeeNomineeType_DL _EmployeeNomineeType_DL;
        private readonly IMapper _mapper;


        public EmployeeNomineeCommon_BL(IEmployeeNominee_DL EmployeeNominee_DL, IMapper mapper, IEmployeeNomineeType_DL EmployeeNomineeType_DL)
        {
            _EmployeeNominee_DL = EmployeeNominee_DL;
            _mapper = mapper;
            _EmployeeNomineeType_DL = EmployeeNomineeType_DL;
        }

        public async Task<EmployeeNomineeResponse> CreateEmployeeNomineeCommon(EmployeeNomineeCommonDto obj_EmployeeNomineeCommonDto)
        {
            
            var employeeNomineeType = _mapper.Map<EmployeeNomineeType>(obj_EmployeeNomineeCommonDto);
            var employeeNominee = _mapper.Map<EmployeeNominee>(obj_EmployeeNomineeCommonDto);

            
            var results = await _EmployeeNomineeType_DL.CreateEmployeeNomineeCommon(employeeNomineeType);
            var result = await _EmployeeNominee_DL.CreateEmployeeNomineeCommon(employeeNominee);

            EmployeeNomineeResponse employeeNomineeResponse = new EmployeeNomineeResponse();
            if (result != null || results != null )
            {
                employeeNomineeResponse.IsSuccessfulEmployeeNominee = true;
            }
            else
            {
                employeeNomineeResponse.Errors = new List<string>();
            }
            return employeeNomineeResponse;

        }

    }
}
