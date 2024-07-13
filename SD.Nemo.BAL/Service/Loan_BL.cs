using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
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
        
        public async Task<LoanResponse> CreateLoanComman(LoanCommanDto obj_LoanCommanDto)
        {
            var employeeLoanPayment = _mapper.Map<EmployeeLoanPayment>(obj_LoanCommanDto);
            var employeeLoanDue = _mapper.Map<EmployeeLoanDue>(obj_LoanCommanDto);

            var resultemployeeLoanPayment = await _Loan_DL.CreateLoanComman(employeeLoanPayment);

            employeeLoanDue.EmployeeLoanPayementId = resultemployeeLoanPayment.EmployeeLoanPaymentId;
            var resultloemployeeLoanDue = await _Loan_DL.CreateLoanComman(employeeLoanDue);

            LoanResponse loanResponse = new LoanResponse();
            if (resultemployeeLoanPayment != null || resultloemployeeLoanDue != null)
            {
                loanResponse.IsSuccessfulLoan = true;
            }
            else
            {
                loanResponse.Errors = new List<string>();
            }
            return loanResponse;

        }

        public async Task<LoanResponse> LoanUpdateComman(LoanCommanDto loanCommanDto)
        {
            var employeeLoanPayment = _mapper.Map<EmployeeLoanPayment>(loanCommanDto);
            var employeeLoanDue = _mapper.Map<EmployeeLoanDue>(loanCommanDto);

           // var amountRecovere = employeeLoanPayment.Balance - employeeLoanRecovery.AmountRecovered;
           // employeeLoanPayment.Balance = amountRecovere;
            var resultemployeeLoanPayment = await _Loan_DL.LoanUpdateComman(employeeLoanPayment);

            employeeLoanDue.EmployeeLoanPayementId = resultemployeeLoanPayment.EmployeeLoanPaymentId;
            var resultemployeeLoanDue = await _Loan_DL.LoanUpdateComman(employeeLoanDue);

            LoanResponse loanResponse = new LoanResponse();
            if (resultemployeeLoanPayment != null || resultemployeeLoanDue != null)
            {
                loanResponse.IsSuccessfulLoan = true;
            }
            else
            {
                loanResponse.Errors = new List<string>();
            }
            return loanResponse;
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

        public List<LoanFieldResponse> LoanList()
        {
            List<Loan> Loanfromdb = _Loan_DL.LoanList();
            List<LoanFieldResponse> loanFieldResponses = _mapper.Map<List<LoanFieldResponse>>(Loanfromdb);
            return loanFieldResponses;
        }

        public async Task<LoanFieldResponse> LoanById(Guid guidLoanId)
        {
            var Loanrequest = await _Loan_DL.LoanById(guidLoanId);
            LoanFieldResponse loanFieldResponse = _mapper.Map<LoanFieldResponse>(Loanrequest);
            return loanFieldResponse;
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

        //public List<EmployeeLoanPaymentFieldResponse> EmployeeLoanPaymentDtoList()
        //{
        //    List<EmployeeLoanPayment> EmployeeLoanPaymentfromdb = _Loan_DL.EmployeeLoanPaymentDtoList();
        //    List<EmployeeLoanPaymentFieldResponse> employeeLoanPaymentFieldResponses = _mapper.Map<List<EmployeeLoanPaymentFieldResponse>>(EmployeeLoanPaymentfromdb);
        //    return employeeLoanPaymentFieldResponses;
        //}

        //public async Task<EmployeeLoanPaymentFieldResponse> EmployeeLoanPaymentById(Guid guidEmployeeLoanPaymentId)
        //{
        //    var EmployeeLoanPaymentDtorequest = await _Loan_DL.EmployeeLoanPaymentById(guidEmployeeLoanPaymentId);
        //    EmployeeLoanPaymentFieldResponse employeeLoanPaymentField = _mapper.Map<EmployeeLoanPaymentFieldResponse>(EmployeeLoanPaymentDtorequest);
        //    return employeeLoanPaymentField;
        //}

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

        //EmployeeLoanDue..............x.........................x.............................x..............................x...........................x

        public List<SalaryLoanPaymentFieldDto> EmployeeLoanPaymnetList()
        {
            List<EmployeeLoanPayment> EemployeeLoanRecoveryfromdb = _Loan_DL.EmployeeLoanPaymnetList();
            List<SalaryLoanPaymentFieldDto> salaryLoanPaymentFieldDtos = _mapper.Map<List<SalaryLoanPaymentFieldDto>>(EemployeeLoanRecoveryfromdb);
            return salaryLoanPaymentFieldDtos;
        }

        public async Task<SalaryLoanPaymentFieldDto> EmployeeLoanPaymentByID(Guid guidEmployeeLoanPaymnetId)
        {
            var employeeLoanDueDtosrequest = await _Loan_DL.EmployeeLoanPaymentByID(guidEmployeeLoanPaymnetId);
            SalaryLoanPaymentFieldDto salaryLoanPaymentField = _mapper.Map<SalaryLoanPaymentFieldDto>(employeeLoanDueDtosrequest);
            return salaryLoanPaymentField;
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

        public List<EmployeeLoanRecoveryFieldResponse> EmployeeLoanRecoveryDtoList()
        {
            List<EmployeeLoanRecovery> EemployeeLoanRecoveryfromdb = _Loan_DL.EmployeeLoanRecoveryDtoList();
            List<EmployeeLoanRecoveryFieldResponse> employeeLoanRecoveryFieldResponses = _mapper.Map<List<EmployeeLoanRecoveryFieldResponse>>(EemployeeLoanRecoveryfromdb);
            return employeeLoanRecoveryFieldResponses;
        }

        public async Task<EmployeeLoanRecoveryFieldResponse> EmployeeLoanRecoveryById(Guid guidEmployeeLoanRecoveryId)
        {
            var employeeLoanRecoveryDtosrequest = await _Loan_DL.EmployeeLoanRecoveryById(guidEmployeeLoanRecoveryId);
            EmployeeLoanRecoveryFieldResponse employeeLoanRecoveryField = _mapper.Map<EmployeeLoanRecoveryFieldResponse>(employeeLoanRecoveryDtosrequest);
            return employeeLoanRecoveryField;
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
