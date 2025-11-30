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
        
        Task<LoanResponse> CreateLoanComman(EmployeeLoanPaymentDto UserForEmployeeLoanPaymentDto);
        
       Task<LoanResponse> LoanUpdateComman(EmployeeLoanPaymentDto UserForEmployeeLoanPaymentDto);

        Task<LoanResponse> CreateLoan(LoanDto UserForLoanDto);

        List<LoanFieldResponse> LoanList();
        List<LoanFieldResponse> LoanListByBranchId(Guid branchId);

        Task<LoanFieldResponse> LoanById(Guid guidLoanId);

        Task<LoanResponse> LoanUpdate(LoanDto UserForLoanDto);

        Task<bool> DeleteLoan(Guid guidLoanId);


        ////EmployeeLoanPaymentResponse...................x.........................x.......................x...............x

        Task<EmployeeLoanPaymentResponse> CreateEmployeeLoanPayment(EmployeeLoanPaymentDto UserForEmployeeLoanPayment);

       

        Task<EmployeeLoanPaymentResponse> EmployeeLoanPaymentUpdate(EmployeeLoanPaymentDto UserForEmployeeLoanPayment);

        Task<bool> DeleteEmployeeLoanPayment(Guid guidEmployeeLoanPaymentId);

        Task<EmployeeLoanPaymentFieldResponse> EmployeeLoandueByID(Guid EmployeeLoanDueId);
        //EmployeeloanDue................x....................x.....................x...........................x...........................x


        List<EmployeeLoanPaymentFieldResponse> EmployeeLoanPaymnetList();
        Task<List<EmployeeLoanPaymentFieldResponse>> EmployeeLoanPaymentListByEmployeeID(Guid EmployeeID);


        Task<EmployeeLoanPaymentFieldResponse> EmployeeLoanPaymentByID(Guid guidEmployeeLoanPaymentId);

        ////EmployeeLoanRecoveryDto..............x..................x....................x..................x...........x


        Task<EmployeeLoanRecoveryResponse> CreateEmployeeLoanRecovery(EmployeeLoanRecoveryDto UserForEmployeeLoanRecovery);

        List<EmployeeLoanRecoveryFieldResponse> EmployeeLoanRecoveryDtoList();

        Task<EmployeeLoanRecoveryFieldResponse> EmployeeLoanRecoveryById(Guid guidEmployeeLoanRecoveryId);
        Task<EmployeeLoanRecoveryFieldResponse> EmployeeLoanRecoverydueById(Guid guiddueid);

        Task<EmployeeLoanRecoveryResponse> EmployeeLoanRecoveryUpdate(EmployeeLoanRecoveryDto UserForEmployeeLoanRecovery);

        Task<bool> DeleteEmployeeLoanRecovery(Guid guidEmployeeLoanRecoveryId);


        //employeeloanrequest----
        Task<EmployeeLoanPaymentResponse> CreateEmployeeLoanRequest(EmployeeloanReqestDto Requestdto);
        List<EmployeeloanResponseDto> EmployeeLoanRequestList();
        List<EmployeeloanResponseDto> EmployeeLoanrequestListByEmployeeID(Guid EmployeeID);

        Task<bool> UpdateLoanRequestStatusAsync(Guid id, string? status);

        Task<List<EmployeeloanResponseDto>> GetLoanRequestsByManagerIdAsync(Guid managerId);

        Task<EmployeeloanResponseDto> GetLoanRequestByIdAsync(Guid requestId);

        Task<List<EmployeeloanResponseDto>> GetAllLoanAction();

    }
}
