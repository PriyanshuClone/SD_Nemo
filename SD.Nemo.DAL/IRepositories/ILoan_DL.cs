using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface ILoan_DL
    {
        
        Task<EmployeeLoanPayment> CreateLoanComman(EmployeeLoanPayment employeeLoanPayment);
        Task<EmployeeLoanDue> CreateLoanComman(EmployeeLoanDue employeeLoanDue);

        Task<EmployeeLoanPayment> LoanUpdateComman(EmployeeLoanPayment employeeLoanPayment);
        Task<EmployeeLoanDue> LoanUpdateComman(EmployeeLoanDue employeeLoanDue);
        Task DeleteDuesByRemarksAsync(Guid paymentId, Guid keepDueId);

        Task<EmployeeLoanDue> LoanDeleteComman(Guid EmployeeLoanDueId);
        Task DeleteEmployeeLoanDuesAsync(List<Guid> ids);
        Task<int> ExecuteRawSql(string sql, params Microsoft.Data.SqlClient.SqlParameter[] parameters);
        Task<int> ExecuteScalarSql(string sql, params Microsoft.Data.SqlClient.SqlParameter[] parameters);

        Task<Loan> CreateLoan(Loan loan);
        List<Loan> LoanList();
        List<Loan> LoanListByBranchId(Guid branchId);
        Task<Loan> LoanById(Guid guidLoanId);

        Task<Loan> LoanUpdate(Loan loan);

        Task<bool> DeleteLoan(Guid guidLoanId);



        ///EmployeeLoanPaymentDto.............x..............x...................x................x..........x..................x


        Task<EmployeeLoanPayment> CreateEmployeeLoanPayment(EmployeeLoanPayment employeeLoanPayment);
      

        Task<EmployeeLoanPayment> EmployeeLoanPaymentUpdate(EmployeeLoanPayment employeeLoanPayment);

        Task<bool> DeleteEmployeeLoanPayment(Guid guidEmployeeLoanPaymentId);

        Task<EmployeeLoanPayment> EmployeeLoandueByID(Guid EmployeeLoanDueId);

        //, Guid guidEmployeeLoanPaymentId
        //EmployeeLaonDue...................x............................x.............................x..................................x

        List<EmployeeLoanPayment> EmployeeLoanPaymnetList();
        Task<List<EmployeeLoanPayment>> EmployeeLoanPaymentListByEmployeeID(Guid EmployeeID);

        Task<EmployeeLoanPayment> EmployeeLoanPaymentByID(Guid guidEmployeeLoanPaymnetId);

        ////EmployeeLoanRecoveryDto.................x................x.........................x............................x.........x


        Task<EmployeeLoanRecovery> CreateEmployeeLoanRecovery(EmployeeLoanRecovery employeeLoanRecovery);
        List<EmployeeLoanRecovery> EmployeeLoanRecoveryDtoList();
        Task<EmployeeLoanRecovery> EmployeeLoanRecoveryById(Guid guidEmployeeLoanRecoveryId);

        Task<EmployeeLoanRecovery> EmployeeLoanRecoverydueById(Guid guiddueid);

        Task<EmployeeLoanRecovery> EmployeeLoanRecoveryUpdate(EmployeeLoanRecovery employeeLoanRecovery);

        Task<bool> DeleteEmployeeLoanRecovery(Guid guidEmployeeLoanRecoveryId);


        /////EmployeeloanRequest---------------------------------------------------------
        Task<EmployeeLoanRequest> CreateEmployeeLoanrequest(EmployeeLoanRequest employeeLoanRequest);

        List<EmployeeLoanRequest> EmployeeLoanrequestList();
        List<EmployeeLoanRequest> EmployeeLoanrequestListByEmployeeID(Guid EmployeeID);


        Task<bool> UpdateColumnLoanRequest(Guid id, string? newValue);
        Task<List<EmployeeLoanRequest>> GetLoanRequestsByManagerIdAsync(Guid managerId);

        Task<EmployeeLoanRequest> GetLoanRequestByIdAsync(Guid requestId);
        Task<List<EmployeeLoanRequest>> GetAllLoanAction();


    }
}
