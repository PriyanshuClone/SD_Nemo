using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface ILoan_BL
    {
        
        Task<LoanResponse> CreateLoanComman(LoanCommanDto UserForLoanCommanDto);
        
       Task<LoanResponse> LoanUpdateComman(LoanCommanDto UserForLoanCommanDto);

        Task<LoanResponse> CreateLoan(LoanDto UserForLoanDto);

        List<LoanFieldResponse> LoanList();

        Task<LoanFieldResponse> LoanById(Guid guidLoanId);

        Task<LoanResponse> LoanUpdate(LoanDto UserForLoanDto);

        Task<bool> DeleteLoan(Guid guidLoanId);


        ////EmployeeLoanPaymentResponse...................x.........................x.......................x...............x

        Task<EmployeeLoanPaymentResponse> CreateEmployeeLoanPayment(EmployeeLoanPaymentDto UserForEmployeeLoanPayment);

        //List<EmployeeLoanPaymentFieldResponse> EmployeeLoanPaymentDtoList();

        //Task<EmployeeLoanPaymentFieldResponse> EmployeeLoanPaymentById(Guid guidEmployeeLoanPaymentId);

        Task<EmployeeLoanPaymentResponse> EmployeeLoanPaymentUpdate(EmployeeLoanPaymentDto UserForEmployeeLoanPayment);

        Task<bool> DeleteEmployeeLoanPayment(Guid guidEmployeeLoanPaymentId);
        //EmployeeloanDue................x....................x.....................x...........................x...........................x


        List<SalaryLoanPaymentFieldDto> EmployeeLoanPaymnetList();

        Task<SalaryLoanPaymentFieldDto> EmployeeLoanPaymentByID(Guid guidEmployeeLoanPaymentId);

        ////EmployeeLoanRecoveryDto..............x..................x....................x..................x...........x


        Task<EmployeeLoanRecoveryResponse> CreateEmployeeLoanRecovery(EmployeeLoanRecoveryDto UserForEmployeeLoanRecovery);

        List<EmployeeLoanRecoveryFieldResponse> EmployeeLoanRecoveryDtoList();

        Task<EmployeeLoanRecoveryFieldResponse> EmployeeLoanRecoveryById(Guid guidEmployeeLoanRecoveryId);

        Task<EmployeeLoanRecoveryResponse> EmployeeLoanRecoveryUpdate(EmployeeLoanRecoveryDto UserForEmployeeLoanRecovery);

        Task<bool> DeleteEmployeeLoanRecovery(Guid guidEmployeeLoanRecoveryId);

    }
}
