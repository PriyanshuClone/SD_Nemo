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
    public class Loan_BL : ILoan_BL
    {

        private readonly ILoan_DL _Loan_DL;
        private readonly IMapper _mapper;


        public Loan_BL(ILoan_DL Loan_DL, IMapper mapper)
        {
            _Loan_DL = Loan_DL;
            _mapper = mapper;
        }

        public async Task<LoanResponse> CreateLoan(LoanDto obj_LoanDto)
        {
            var loan = _mapper.Map<Loan>(obj_LoanDto);
            var result = await _Loan_DL.CreateLoan(loan);
            LoanResponse loanResponse = new LoanResponse();
            if (result != null)
            {
                loanResponse.IsSuccessfulLoan = true;
            }
            else
            {
                loanResponse.Errors = new List<string>();
            }
            return loanResponse;

        }

        public List<LoanDto> LoanList()
        {
            List<Loan> Loanfromdb = _Loan_DL.LoanList();
            List<LoanDto> loanDtos = _mapper.Map<List<LoanDto>>(Loanfromdb);
            return loanDtos;
        }

        public async Task<LoanDto> LoanById(Guid guidLoanId)
        {
            var Loanrequest = await _Loan_DL.LoanById(guidLoanId);
            LoanDto loanDto = _mapper.Map<LoanDto>(Loanrequest);
            return loanDto;
        }

        public async Task<LoanResponse> LoanUpdate(LoanDto loanDto)
        {
            Loan loan = _mapper.Map<Loan>(loanDto);

            var result = await _Loan_DL.LoanUpdate(loan);
            LoanResponse loanResponse = new LoanResponse();
            if (result != null)
            {
                loanResponse.IsSuccessfulLoan = true;
            }
            else
            {
                loanResponse.Errors = new List<string>();
            }
            return loanResponse;
        }

        public async Task<bool> DeleteLoan(Guid guidLoanId)
        {
            var LoanToDelet = await _Loan_DL.DeleteLoan(guidLoanId);
            return LoanToDelet != null;

          
        }



        ////EmployeeLoanPaymentDto...........x....................x..............x..................x....................x



        public async Task<EmployeeLoanPaymentResponse> CreateEmployeeLoanPayment(EmployeeLoanPaymentDto obj_EmployeeLoanPaymentDto)
        {
            var employeeLoanPayment = _mapper.Map<EmployeeLoanPayment>(obj_EmployeeLoanPaymentDto);
            var result = await _Loan_DL.CreateEmployeeLoanPayment(employeeLoanPayment);
            EmployeeLoanPaymentResponse employeeLoanPaymentResponse = new EmployeeLoanPaymentResponse();
            if (result != null)
            {
                employeeLoanPaymentResponse.IsSuccessfulEmployeeLoanPaymentResponse = true;
            }
            else
            {
                employeeLoanPaymentResponse.Errors = new List<string>();
            }
            return employeeLoanPaymentResponse;

        }

        public List<EmployeeLoanPaymentDto> EmployeeLoanPaymentDtoList()
        {
            List<EmployeeLoanPayment> EmployeeLoanPaymentfromdb = _Loan_DL.EmployeeLoanPaymentDtoList();
            List<EmployeeLoanPaymentDto> employeeLoanPaymentDtos = _mapper.Map<List<EmployeeLoanPaymentDto>>(EmployeeLoanPaymentfromdb);
            return employeeLoanPaymentDtos;
        }

        public async Task<EmployeeLoanPaymentDto> EmployeeLoanPaymentById(Guid guidEmployeeLoanPaymentId)
        {
            var EmployeeLoanPaymentDtorequest = await _Loan_DL.EmployeeLoanPaymentById(guidEmployeeLoanPaymentId);
            EmployeeLoanPaymentDto employeeLoanPaymentDto = _mapper.Map<EmployeeLoanPaymentDto>(EmployeeLoanPaymentDtorequest);
            return employeeLoanPaymentDto;
        }

        public async Task<EmployeeLoanPaymentResponse> EmployeeLoanPaymentUpdate(EmployeeLoanPaymentDto employeeLoanPaymentDto)
        {
            EmployeeLoanPayment employeeLoanPayment = _mapper.Map<EmployeeLoanPayment>(employeeLoanPaymentDto);

            var result = await _Loan_DL.EmployeeLoanPaymentUpdate(employeeLoanPayment);
            EmployeeLoanPaymentResponse employeeLoanPaymentResponse = new EmployeeLoanPaymentResponse();
            if (result != null)
            {
                employeeLoanPaymentResponse.IsSuccessfulEmployeeLoanPaymentResponse = true;
            }
            else
            {
                employeeLoanPaymentResponse.Errors = new List<string>();
            }
            return employeeLoanPaymentResponse;
        }

        public async Task<bool> DeleteEmployeeLoanPayment(Guid guidEmployeeLoanPaymentId)
        {
            var employeeLoanPaymentToDelet = await _Loan_DL.DeleteEmployeeLoanPayment(guidEmployeeLoanPaymentId);
            return employeeLoanPaymentToDelet != null;


        }



        ////EmployeeLoanRecoveryDto..............x..................x...................x.....................x............x



        public async Task<EmployeeLoanRecoveryResponse> CreateEmployeeLoanRecovery(EmployeeLoanRecoveryDto obj_EmployeeLoanRecoveryDto)
        {
            var employeeLoanRecovery = _mapper.Map<EmployeeLoanRecovery>(obj_EmployeeLoanRecoveryDto);
            var result = await _Loan_DL.CreateEmployeeLoanRecovery(employeeLoanRecovery);
            EmployeeLoanRecoveryResponse employeeLoanRecoveryResponse = new EmployeeLoanRecoveryResponse();
            if (result != null)
            {
                employeeLoanRecoveryResponse.IsSuccessfulEmployeeLoanRecoveryResponse = true;
            }
            else
            {
                employeeLoanRecoveryResponse.Errors = new List<string>();
            }
            return employeeLoanRecoveryResponse;

        }

        public List<EmployeeLoanRecoveryDto> EmployeeLoanRecoveryDtoList()
        {
            List<EmployeeLoanRecovery> EemployeeLoanRecoveryfromdb = _Loan_DL.EmployeeLoanRecoveryDtoList();
            List<EmployeeLoanRecoveryDto> employeeLoanRecoveryDtos = _mapper.Map<List<EmployeeLoanRecoveryDto>>(EemployeeLoanRecoveryfromdb);
            return employeeLoanRecoveryDtos;
        }

        public async Task<EmployeeLoanRecoveryDto> EmployeeLoanRecoveryById(Guid guidEmployeeLoanRecoveryId)
        {
            var employeeLoanRecoveryDtosrequest = await _Loan_DL.EmployeeLoanRecoveryById(guidEmployeeLoanRecoveryId);
            EmployeeLoanRecoveryDto employeeLoanRecoveryDto = _mapper.Map<EmployeeLoanRecoveryDto>(employeeLoanRecoveryDtosrequest);
            return employeeLoanRecoveryDto;
        }

        public async Task<EmployeeLoanRecoveryResponse> EmployeeLoanRecoveryUpdate(EmployeeLoanRecoveryDto employeeLoanRecoveryDto)
        {
            EmployeeLoanRecovery employeeLoanRecovery = _mapper.Map<EmployeeLoanRecovery>(employeeLoanRecoveryDto);

            var result = await _Loan_DL.EmployeeLoanRecoveryUpdate(employeeLoanRecovery);
            EmployeeLoanRecoveryResponse employeeLoanRecoveryResponse = new EmployeeLoanRecoveryResponse();
            if (result != null)
            {
                employeeLoanRecoveryResponse.IsSuccessfulEmployeeLoanRecoveryResponse = true;
            }
            else
            {
                employeeLoanRecoveryResponse.Errors = new List<string>();
            }
            return employeeLoanRecoveryResponse;
        }

        public async Task<bool> DeleteEmployeeLoanRecovery(Guid guidEmployeeLoanRecoveryId)
        {
            var EmployeeLoanRecoveryToDelet = await _Loan_DL.DeleteEmployeeLoanRecovery(guidEmployeeLoanRecoveryId);
            return EmployeeLoanRecoveryToDelet != null;


        }


    }
}
