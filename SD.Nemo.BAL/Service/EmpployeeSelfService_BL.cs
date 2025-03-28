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
    public class EmpployeeSelfService_BL :IEmployeeSelfservice_BL
    {
         private readonly IEmployeeSelfService_DL _employeeSelfService_DL;
        private readonly IMapper _mapper;

        public EmpployeeSelfService_BL(IEmployeeSelfService_DL employeeSelfService_DL, IMapper mapper)
        {
            _employeeSelfService_DL = employeeSelfService_DL;   
            _mapper = mapper;
        }

      


        //public async Task<EmployeeSelfDTO> GetEmployeeById(Guid employeeId)
        //{

        //    var EmployeeSelfDTO = await _employeeSelfService_DL.GetEmployeeById(employeeId);
        //    EmployeeSelfDTO selfservices = _mapper.Map<EmployeeSelfDTO>(EmployeeSelfDTO);
        //    return selfservices;
        //}



        public async Task<EmployeeSelfDTO> GetEmployeeById(Guid employeeId)
        {
            var employeeEntity = await _employeeSelfService_DL.GetEmployeeById(employeeId);

            if (employeeEntity == null)
            {
                return null; 
            }

            EmployeeSelfDTO employeeDTO = new EmployeeSelfDTO
            {
                EmployeeFirstName = employeeEntity.EmployeeFirstName,
                EmployeeLastName = employeeEntity.EmployeeLastName,
                Email = employeeEntity.EmployeeContactDetails.Select(c => c.Email).FirstOrDefault(),
                PrimaryMobileNo = employeeEntity.EmployeeContactDetails.Select(c => c.PrimaryMobileNo).FirstOrDefault(),
                AddressLine = employeeEntity.AddressDetailes.Select(c => c.AddressLine).FirstOrDefault(),
                PinCode = employeeEntity.AddressDetailes.Select(c => c.PinCode).FirstOrDefault(),
                City = employeeEntity.AddressDetailes.Select(c => c.CityId.ToString()) .FirstOrDefault(),
                Country = employeeEntity.AddressDetailes.Select(c => c.CountryId.ToString()).FirstOrDefault(),
                State = employeeEntity.AddressDetailes.Select(c => c.StateId.ToString()).FirstOrDefault()
            };

            return employeeDTO;
        }




    }
}
