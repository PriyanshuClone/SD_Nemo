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
        Task<LoanResponse> CreateLoan(LoanDto UserForLoanDto);

        List<LoanDto> LoanList();

        Task<LoanDto> LoanById(Guid guidLoanId);

        Task<LoanResponse> LoanUpdate(LoanDto UserForLoanDto);

        Task<bool> DeleteLoan(Guid guidLoanId);


        ////EmployeeLoanPaymentResponse...................x.........................x.......................x...............x

        Task<EmployeeLoanPaymentResponse> CreateEmployeeLoanPayment(EmployeeLoanPaymentDto UserForEmployeeLoanPayment);

        List<EmployeeLoanPaymentDto> EmployeeLoanPaymentDtoList();

        Task<EmployeeLoanPaymentDto> EmployeeLoanPaymentById(Guid guidEmployeeLoanPaymentId);

        Task<EmployeeLoanPaymentResponse> EmployeeLoanPaymentUpdate(EmployeeLoanPaymentDto UserForEmployeeLoanPayment);

        Task<bool> DeleteEmployeeLoanPayment(Guid guidEmployeeLoanPaymentId);


        ////EmployeeLoanRecoveryDto..............x..................x....................x..................x...........x


        Task<EmployeeLoanRecoveryResponse> CreateEmployeeLoanRecovery(EmployeeLoanRecoveryDto UserForEmployeeLoanRecovery);

        List<EmployeeLoanRecoveryDto> EmployeeLoanRecoveryDtoList();

        Task<EmployeeLoanRecoveryDto> EmployeeLoanRecoveryById(Guid guidEmployeeLoanRecoveryId);

        Task<EmployeeLoanRecoveryResponse> EmployeeLoanRecoveryUpdate(EmployeeLoanRecoveryDto UserForEmployeeLoanRecovery);

        Task<bool> DeleteEmployeeLoanRecovery(Guid guidEmployeeLoanRecoveryId);

    }
}
