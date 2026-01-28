using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class Salary_BL : ISalary_BL
    {
        private readonly ISalary_DL _Salary_DL;
        private readonly IMapper _mapper;
        private readonly Guid _tdsPayHeadId;


        public Salary_BL(ISalary_DL Salary_DL, IMapper mapper)
        {
            _Salary_DL = Salary_DL;
            _mapper = mapper;
        }

        public async Task<List<SalaryEmployeeDetailsFieldDto>> SalaryEmployeeDetailList(Guid guidEmployeeId, string EmployeeCode, string AttendanceMonth, string Year)
        {
            var employeeDetailsFromDb = await _Salary_DL.SalaryEmployeeDetailList(guidEmployeeId, EmployeeCode, AttendanceMonth, Year);
            var salaryEmployeeDetailsFieldDtos = _mapper.Map<List<SalaryEmployeeDetailsFieldDto>>(employeeDetailsFromDb);
            return salaryEmployeeDetailsFieldDtos;
        }



        public async Task<SalaryResponse> CreateSalary(SalaryDto obj_SalaryDto)
        {
            var salary = _mapper.Map<Salary>(obj_SalaryDto);

            // Check if salary already exists for this employee, month, and year
            if (salary.EmployeeId.HasValue && !string.IsNullOrEmpty(salary.Month) && !string.IsNullOrEmpty(salary.SalaryYear))
            {
                var existingSalary = await _Salary_DL.SalaryByEmployeeIdandMonth(salary.EmployeeId.Value, salary.Month, salary.SalaryYear);
                if (existingSalary != null)
                {
                    // Delete existing salary to avoid duplicates
                    await HandleSalaryDeletion(existingSalary, salary.EmployeeId.Value, salary.Month, salary.SalaryYear);
                }
            }

            var salaryDetailList = _mapper.Map<List<SalaryDetail>>(obj_SalaryDto.SalaryDetailDtos);
            var salaryLoanRecoveryList = _mapper.Map<List<SalaryLoanRecovery>>(obj_SalaryDto.SalaryLoanRecoveryDtos);


            var resultsalary = await _Salary_DL.CreateSalary(salary);

            var resultSalaryDetail = await _Salary_DL.CreateSalary(salaryDetailList);

            var resultSalaryLoanRecovery = await _Salary_DL.CreateSalary(salaryLoanRecoveryList);

            // Update salary summary for the month
            if (!string.IsNullOrEmpty(salary.Month) && !string.IsNullOrEmpty(salary.SalaryYear))
            {
                try
                {
                    await _Salary_DL.UpdateOrCreateSalarySummary(salary.Month, salary.SalaryYear);
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "Failed to update salary summary for Month: {Month}, Year: {Year}", salary.Month, salary.SalaryYear);
                }
            }

            SalaryResponse salaryResponse = new SalaryResponse();
            if (resultsalary != null && resultSalaryDetail != null && resultSalaryLoanRecovery != null)
            {
                salaryResponse.IsSuccessSalaryResponse = true;
            }
            else
            {
                salaryResponse.Errors = new List<string>();
            }
            return salaryResponse;

        }



        //public List<SalaryFieldResponseDto> SalaryList()
        //{
        //    List<Salary> Salaryfromdb = _Salary_DL.SalaryList();
        //    List<SalaryFieldResponseDto> salaryFieldResponseDtos = _mapper.Map<List<SalaryFieldResponseDto>>(Salaryfromdb);
        //    return salaryFieldResponseDtos;
        //}

        public async Task<SalaryFieldResponseDto> SalaryByMonth(string Month)
        {
            var salaryrequestByMonth = await _Salary_DL.SalaryByMonth(Month);
            SalaryFieldResponseDto salaryFieldResponseDto = _mapper.Map<SalaryFieldResponseDto>(salaryrequestByMonth);
            return salaryFieldResponseDto;
        }

        public async Task<List<SalaryFieldResponseDto>> SalaryList(Guid? branchId, string? month, string? year)
        {
            List<Salary> salaryFromDb = await _Salary_DL.SalaryList(branchId, month, year);
            List<SalaryFieldResponseDto> salaryFieldResponseDtos = _mapper.Map<List<SalaryFieldResponseDto>>(salaryFromDb);
            return salaryFieldResponseDtos;
        }




        public async Task<SalaryFieldResponseDto> SalaryById(Guid guidSalaryId)
        {
            var salaryrequest = await _Salary_DL.SalaryById(guidSalaryId);
            SalaryFieldResponseDto salaryFieldResponseDto = _mapper.Map<SalaryFieldResponseDto>(salaryrequest);
            return salaryFieldResponseDto;
        }

        public async Task<SalaryResponse> SalaryUpdate(SalaryUpdateDto salaryUpdateDto)
        {
            var salary = _mapper.Map<Salary>(salaryUpdateDto);
            var guidSalaryId = salary.SalaryID;
            var salaryDetail = await _Salary_DL.SalaryById(guidSalaryId);
            if (salaryDetail.EmployeeAttendanceId == salaryUpdateDto.EmployeeAttendanceDto.EmployeeAttendanceId)
            {
                var employeeAttendanceUpdate = _mapper.Map<EmployeeAttendance>(salaryUpdateDto.EmployeeAttendanceDto);

                var employeeAttendanceUpdateResult = await _Salary_DL.SalaryEmployeeAttendanceUpdate(employeeAttendanceUpdate);

            }

            var salaryDetailList = _mapper.Map<List<SalaryDetail>>(salaryUpdateDto.SalaryDetailDtos);

            salary.EmployeeAttendanceId = salaryUpdateDto.EmployeeAttendanceDto.EmployeeAttendanceId;
            var resultsalary = await _Salary_DL.SalaryUpdate(salary);
            var resultSalaryDetail = await _Salary_DL.SalaryUpdate(salaryDetailList);
            if (salaryUpdateDto.SalaryLoanRecoveryDtos != null)
            {
                var salaryLoanRecoveryList = _mapper.Map<List<SalaryLoanRecovery>>(salaryUpdateDto.SalaryLoanRecoveryDtos);

                var resultSalaryLoanRecovery = await _Salary_DL.SalaryUpdate(salaryLoanRecoveryList);
            }

            SalaryResponse salaryResponse = new SalaryResponse();
            if (resultsalary != null && resultSalaryDetail != null)
            {
                salaryResponse.IsSuccessSalaryResponse = true;
            }
            else
            {
                salaryResponse.Errors = new List<string>();
            }
            return salaryResponse;
        }








        public async Task<bool> DeleteSalary(Guid salaryId)
        {
            // Retrieve salary data by ID
            var salaryData = await _Salary_DL.SalaryById(salaryId);

            if (salaryData != null)
            {
                // First, delete the salary record
                var deleteSalaryResult = await _Salary_DL.DeleteSalary(salaryId);

                if (!deleteSalaryResult)
                {
                    // If salary deletion fails, exit early
                    return false;
                }

                // Process related salary loan recoveries after salary deletion
                foreach (var loanRecoveryDto in salaryData.SalaryLoanRecoveries)
                {
                    // Retrieve loan details for reverting balance
                    var loanDetails = await _Salary_DL.LoanPaymentAndDueListforDelete(
                        loanRecoveryDto.EmployeeLoanRecovery.EmployeeLoanDueId,
                        salaryData.EmployeeId,
                        salaryData.Month,
                        salaryData.SalaryYear);

                    if (loanDetails != null)
                    {
                        // Revert balance in loan payment
                        var updatedBalance = loanDetails.Balance + loanRecoveryDto.EmployeeLoanRecovery.AmountRecovered;
                        await _Salary_DL.UpdateColumnLoanPayment(loanDetails.EmployeeLoanPaymentId, updatedBalance);

                        // Update loan dues status to "Unpaid"
                        foreach (var loanDue in loanDetails.EmployeeLoanDues)
                        {
                            const string revertRemark = "Unpaid";
                            await _Salary_DL.UpdateColumnLoanDue(loanDue.EmployeeLoanDueId, revertRemark);

                            if (updatedBalance != 0)
                            {
                                var LoanStatus = "Open";
                                await _Salary_DL.UpdateColumnLoanPaymentStatus(loanDetails.EmployeeLoanPaymentId, LoanStatus);

                            }
                        }
                    }

                    // Delete loan recovery record
                    await _Salary_DL.DeleteEmployeeLoanRecoverySalary(loanRecoveryDto.EmployeeLoanRecoveryId);
                }

                // If all operations succeed, return true
                return true;
            }

            // If salaryData is null, directly delete the salary
            return await _Salary_DL.DeleteSalary(salaryId);
        }










        //public List<SalaryFieldResponseDto> SalaryPaySlipList()
        //{
        //    // Fetch data from repository
        //    List<Salary> salariesFromDb = _Salary_DL.SalaryPaySlipList();

        //    // Map the base Salary data to SalaryFieldResponseDto
        //    List<SalaryFieldResponseDto> salaryFieldResponseDtos = _mapper.Map<List<SalaryFieldResponseDto>>(salariesFromDb);

        //    // Iterate through each SalaryFieldResponseDto to group SalaryDetailFieldDto data
        //    foreach (var salaryDto in salaryFieldResponseDtos)
        //    {
        //        // Group SalaryDetailFieldDtos based on PayHeadGroupName, SerialNumber, and PayHeadName
        //        var groupedSalaryDetails = salaryDto.SalaryDetailFieldDtos
        //            .GroupBy(detail => new
        //            {
        //                detail.PayHeadGroupName,
        //                detail.SerialNumber,
        //                detail.PayHeadName
        //            })
        //            .OrderBy(group => group.Key.PayHeadGroupName) // Order by PayHeadGroupName
        //            .ThenBy(group => group.Key.SerialNumber)      // Then order by SerialNumber
        //            .Select(group => new SalaryDetailFieldDto
        //            {
        //                PayHead = group.First().PayHead, // Set the PayHead details
        //                PayHeadId = group.First().PayHeadId, // Use the first item in the group for consistency
        //                SalaryID = group.First().SalaryID,
        //                EmployeeCtcDetail = group.First().EmployeeCtcDetail,
        //                EmployeeCtcDetailId = group.First().EmployeeCtcDetailId,
        //                Amount = group.Sum(detail => detail.Amount), // Sum up amounts in the group
        //                SalaryDetailId = Guid.NewGuid() // Generate a new ID for the grouped entry
        //            }).ToList();

        //        // Replace the original SalaryDetailFieldDtos with the grouped ones
        //        salaryDto.SalaryDetailFieldDtos = groupedSalaryDetails;
        //    }

        //    return salaryFieldResponseDtos;
        //}



        public async Task<List<SalaryFieldResponseDto>> SalaryPaySlipList(Guid employeeId, string month, string salaryYear)
        {
            // Fetch data asynchronously from repository with condition
            List<Salary> salariesFromDb = await _Salary_DL.SalaryPaySlipList(employeeId, month, salaryYear);

            // Map the base Salary data to SalaryFieldResponseDto
            List<SalaryFieldResponseDto> salaryFieldResponseDtos = _mapper.Map<List<SalaryFieldResponseDto>>(salariesFromDb);

            // Grouping and transforming SalaryDetailFieldDtos
            foreach (var salaryDto in salaryFieldResponseDtos)
            {
                var groupedSalaryDetails = salaryDto.SalaryDetailFieldDtos
                    .Where(detail => detail.PayHead != null && 
                                     !string.Equals(detail.PayHead.IncludeInSalarySlip, "false", StringComparison.OrdinalIgnoreCase) && 
                                     !string.Equals(detail.PayHead.IncludeInSalarySlip, "no", StringComparison.OrdinalIgnoreCase))
                    .GroupBy(detail => new
                    {
                        detail.PayHeadGroupName,
                        detail.SerialNumber,
                        detail.PayHeadName
                    })
                    .OrderBy(group => group.Key.PayHeadGroupName)
                    .ThenBy(group => group.Key.SerialNumber)
                    .Select(group => new SalaryDetailFieldDto
                    {
                        PayHead = group.First().PayHead,
                        PayHeadId = group.First().PayHeadId,
                        SalaryID = group.First().SalaryID,
                        EmployeeCtcDetail = group.First().EmployeeCtcDetail,
                        EmployeeCtcDetailId = group.First().EmployeeCtcDetailId,
                        Amount = group.Sum(detail => detail.Amount),
                        SalaryDetailId = Guid.NewGuid()
                    }).ToList();

                // Replace original with grouped results
                salaryDto.SalaryDetailFieldDtos = groupedSalaryDetails;
            }

            return salaryFieldResponseDtos;
        }



        public async Task<List<SalaryEmployeeDetailsFieldDto>> SalaryBulkList(Guid? BranchID, Guid? DepartmetId, Guid? DesignationID, string AttendanceMonth, string AttendanceYear)
        {

            var esiMonthLimit = _Salary_DL.ESICalculationMonthLimitList(BranchID).FirstOrDefault();

            if (esiMonthLimit != null)
            {



                // Step 2: Check if current month matches either limit month
                if (esiMonthLimit.FirstMonth.Equals(AttendanceMonth, StringComparison.OrdinalIgnoreCase) ||
                    esiMonthLimit.SecondMonth.Equals(AttendanceMonth, StringComparison.OrdinalIgnoreCase))
                {
                    // Step 3: Call DL method to update high salary ESI_EE values
                    await _Salary_DL.UpdateESIForHighSalaryEmployeesAsync();

                }
            }



            var employeeDetailsFromDb = await _Salary_DL.SalaryBulkList(BranchID, DepartmetId, DesignationID, AttendanceMonth, AttendanceYear);
            var salaryEmployeeDetailsFieldDtos = _mapper.Map<List<SalaryEmployeeDetailsFieldDto>>(employeeDetailsFromDb);
            return salaryEmployeeDetailsFieldDtos;
        }



        //--------------------------------------------------------------------------------------------------tem code ---------------------------------------------------//
        //public async Task<SalaryResponse> CreateBulkSalary(SalaryBulkDto obj_SalaryBulkDto)
        //{
        //    Log.Information("Entering CreateBulkSalary in Business Layer with data: {@CreateBulkSalary}", obj_SalaryBulkDto);
        //    // Mapping the salarySecondDtos to the Salary model
        //    var salaryResponse = new SalaryResponse
        //    {
        //        Errors = new List<string>(),
        //        IsSuccessSalaryResponse = true // Default to true, set to false if any errors occur
        //    };


        //    foreach (var data in obj_SalaryBulkDto.SalarySecondDtos)
        //    {
        //        var guidEmployeeId = data.EmployeeId;
        //        var month = data.Month;
        //        var Year = data.SalaryYear;
        //        Log.Information($"Processing Employee ID: {data.EmployeeId}, Month: {data.Month}, Year: {data.SalaryYear}");

        //        var salaryDeleteData = await _Salary_DL.SalaryByEmployeeIdandMonth(guidEmployeeId,month,Year);
        //        //var LoanDetailforRevart = await _Salary_DL.LoanPaymentAndDueList(guidEmployeeId);
        //        var LoanDetailforRevart = await _Salary_DL.LoanPaymentAndDueListforDelete(guidEmployeeId,month ,Year);


        //        if (salaryDeleteData != null )
        //        {
        //            Log.Information($"Existing salary found for Employee ID: {data.EmployeeId}. Deleting it.");
        //            var DeleteSalary = await _Salary_DL.DeleteSalary(salaryDeleteData.SalaryID);
        //            Log.Information("Deleted Salary ID: {SalaryID}", salaryDeleteData.SalaryID);
        //            Log.Error($"Error deleting Salary ID: {salaryDeleteData.SalaryID}");

        //            foreach (var dataSalaryLoanRecoveryDtos in salaryDeleteData.SalaryLoanRecoveries)
        //            {
        //                if (LoanDetailforRevart != null)
        //                {
        //                    var totalbalance = LoanDetailforRevart.Balance;
        //                    var RevertValue = totalbalance + dataSalaryLoanRecoveryDtos.EmployeeLoanRecovery.AmountRecovered;
        //                    var resultUpdateBalanceInLoanPayment = await _Salary_DL.UpdateColumnLoanPayment(LoanDetailforRevart.EmployeeLoanPaymentId, RevertValue);

        //                    foreach (var dataRevert in LoanDetailforRevart.EmployeeLoanDues)
        //                    {
        //                        string RevertRemark = "Unpaid";
        //                        var UpdateRecoveryStatusInLoanPayment = await _Salary_DL.UpdateColumnLoanDue(dataRevert.EmployeeLoanDueId, RevertRemark);
        //                    }
        //                }

        //                var DeleteRecovery = await _Salary_DL.DeleteEmployeeLoanRecoverySalary(dataSalaryLoanRecoveryDtos.EmployeeLoanRecoveryId);

        //                Log.Information("Deleted Loan Recovery ID: {LoanRecoveryId}", dataSalaryLoanRecoveryDtos.EmployeeLoanRecoveryId);
        //                Log.Error($"Error deleting Loan Recovery ID: {dataSalaryLoanRecoveryDtos.EmployeeLoanRecoveryId}");

        //            }

        //        }

        //       //  var salaryList = _mapper.Map<List<Salary>>(obj_SalaryBulkDto.SalarySecondDtos);
        //        var salaryList = _mapper.Map<Salary>(data);

        //        Log.Information("Entering _Salary_DL.CreateBulkSalaryin Database Layer with data: {@salaryList}", salaryList);
        //        var resultSalary = await _Salary_DL.CreateBulkSalary(salaryList); // Saving the main salary data

        //        var resultSalaryID = resultSalary.SalaryID;

        //        // Handling SalaryDetailDtos
        //        foreach (var salaryDetailDtos in data.SalaryDetailDtos)
        //        {
        //            if (salaryDetailDtos != null)
        //            {
        //                var salaryDetailList = _mapper.Map<SalaryDetail>(salaryDetailDtos);
        //                if (resultSalaryID != null)
        //                {
        //                    salaryDetailList.SalaryID = resultSalaryID;
        //                }

        //                var resultSalaryDetail = await _Salary_DL.CreateSalaryDetail(salaryDetailList); // Saving SalaryDetails
        //                Log.Information("Processed Salary Detail for Employee ID: {SalaryID}", resultSalaryID);
        //            }
        //        }


        //        // Get existing details from the database
        //        var EmployeeId = data.EmployeeId;
        //        var LoanDetailfromdb = await _Salary_DL.LoanPaymentAndDueList(EmployeeId);
        //        if (LoanDetailfromdb != null)
        //        {
        //          Log.Information("Loan Details fetched for Employee ID: {EmployeeId}, Balance: {Balance}", EmployeeId, LoanDetailfromdb.Balance);

        //            foreach (var dataloan in LoanDetailfromdb.EmployeeLoanDues)
        //            {
        //                var balance = LoanDetailfromdb.Balance;

        //                var dueAmount = dataloan.InstallmentAmountDue;
        //                string DueMonthName = dataloan.DueDate.Value.ToString("MMMM"); // Full month name (e.g., "September")
        //                string DueYearName = dataloan.DueDate.Value.ToString("yyyy"); // Full month name (e.g., "September")

        //                string SalaryMonth = data.Month;
        //                string SalaryYear = data.SalaryYear;

        //                Log.Information("Checking loan dues for Employee ID: {EmployeeId}, Due Month: " +
        //                    "{DueMonth}, Due Year: {DueYear}, Salary Month: {SalaryMonth}, Salary Year: {SalaryYear}", EmployeeId, DueMonthName, DueYearName, SalaryMonth, SalaryYear);

        //                //if (salaryLoanRecoveryDtos != null )
        //                if (balance > 0 && dueAmount > 0 && DueMonthName == SalaryMonth && DueYearName == SalaryYear)
        //                {
        //                    Log.Information("Loan Dues match found for Employee ID: " +
        //                        "{EmployeeId}. Balance: {Balance}, DueAmount: {DueAmount}", EmployeeId, balance, dueAmount);
        //                    // Handling SalaryLoanRecoveryDtos
        //                    var salaryLoanRecoveryDtos = data.SalaryLoanRecoveryDtos;
        //                    Log.Information("entering _Salary_DL.CreateBulkSalaryLoanRecovery:{salaryLoanRecoveryDtos}", salaryLoanRecoveryDtos);


        //                    foreach (var loanRecoveryDto in salaryLoanRecoveryDtos)
        //                    {
        //                        // Mapping SalaryLoanRecoveryDto


        //                        var salaryLoanRecoveryList = _mapper.Map<SalaryLoanRecovery>(loanRecoveryDto);

        //                        // Handling EmployeeLoanRecoveryDto within SalaryLoanRecoveryDto
        //                        // if (loanRecoveryDto.EmployeeLoanRecoveryDto != null)
        //                        //{
        //                        Log.Information("entering _Salary_DL.CreateBulkSalaryLoanRecovery:{salaryLoanRecoveryList}", salaryLoanRecoveryList);
        //                        var employeeLoanRecovery = _mapper.Map<EmployeeLoanRecovery>(loanRecoveryDto.EmployeeLoanRecoveryDto);
        //                        Log.Information("Entering  _Salary_DL.CreateBulkEmployeeLoanRecovery:{EmployeeLoanRecoveryDto}" , employeeLoanRecovery);
        //                        var resultEmployeeLoanRecovery = await _Salary_DL.CreateBulkEmployeeLoanRecovery(employeeLoanRecovery); // Saving EmployeeLoanRecovery
        //                                                                                                                                //  }
        //                        Log.Error("Failed to save EmployeeLoanRecovery for Employee ID: {EmployeeId}", EmployeeId); 
        //                        // return await _Salary_DL.UpdateColumnAsync(updateColumnDto.Id, updateColumnDto.NewValue);
        //                        var NewValue = balance - employeeLoanRecovery.AmountRecovered;
        //                        var resultUpdateBalanceInLoanPayment = await _Salary_DL.UpdateColumnLoanPayment(LoanDetailfromdb.EmployeeLoanPaymentId, NewValue);

        //                        Log.Error("Failed to update loan balance for EmployeeLoanPaymentId: {EmployeeLoanPaymentId}", LoanDetailfromdb.EmployeeLoanPaymentId);
        //                        Log.Information("Loan balance updated successfully for EmployeeLoanPaymentId: {EmployeeLoanPaymentId}. New Balance: {NewValue}", LoanDetailfromdb.EmployeeLoanPaymentId, NewValue);
        //                        var UpdateRecoveryStatusInLoanPayment = await _Salary_DL.UpdateColumnLoanDue(dataloan.EmployeeLoanDueId, employeeLoanRecovery.Remarks);

        //                        Log.Error("Failed to update loan due recovery status for LoanDueId: {LoanDueId}", dataloan.EmployeeLoanDueId);
        //                        Log.Information("Loan due recovery status updated successfully for LoanDueId: {LoanDueId}", dataloan.EmployeeLoanDueId);
        //                        salaryLoanRecoveryList.EmployeeLoanRecoveryId = employeeLoanRecovery.EmployeeLoanRecoveryId;
        //                        var resultSalaryLoanRecovery = await _Salary_DL.CreateBulkSalaryLoanRecovery(salaryLoanRecoveryList);
        //                        Log.Error("Failed to save SalaryLoanRecovery for Employee ID: {EmployeeId}", EmployeeId);
        //                        Log.Information("SalaryLoanRecovery saved successfully for Employee ID: {EmployeeId}", EmployeeId);

        //                    }
        //                }
        //            }
        //        }
        //        Log.Fatal("No Loan Details found for Employee ID: {EmployeeId}", EmployeeId);

        //        if (resultSalary == null)
        //        {
        //            Log.Fatal("Failed to create Salary or related data for Employee ID: {EmployeeId}", data.EmployeeId);
        //            salaryResponse.Errors = salaryResponse.Errors.Append($"Failed to create Salary, Salary Details, or Loan Recovery for Employee ID: {guidEmployeeId}").ToList();
        //            salaryResponse.IsSuccessSalaryResponse = false;
        //        }

        //        Log.Information("Completed processing Loan Details for Employee ID: {EmployeeId}", data.EmployeeId);

        //    }

        //    // Preparing the response
        //    //SalaryResponse salaryResponse = new SalaryResponse();
        //    //if (salaryList != null)
        //    //{
        //    //    salaryResponse.IsSuccessSalaryResponse = true;
        //    //}
        //    //else
        //    //{
        //    //    salaryResponse.Errors = new List<string> { "Failed to save salary data" };
        //    //}
        //    Log.Information("Exiting CreateBulkSalary in Business Layer with data: {@CreateBulkSalary}", obj_SalaryBulkDto);
        //    return salaryResponse;
        //}
        public async Task<SalaryResponse> CreateBulkSalary(SalaryBulkDto obj_SalaryBulkDto)
        {
            var salaryResponse = new SalaryResponse
            {
                Errors = new List<string>(),
                IsSuccessSalaryResponse = true
            };

            using var transaction = await _Salary_DL.BeginTransactionAsync();

            try
            {
                var allSalaries = new List<Salary>();
                var allSalaryDetails = new List<SalaryDetail>();
                var allEmployeeLoanRecoveries = new List<EmployeeLoanRecovery>();
                var allSalaryLoanRecoveries = new List<SalaryLoanRecovery>();

                foreach (var data in obj_SalaryBulkDto.SalarySecondDtos)
                {
                    var employeeId = data.EmployeeId ?? Guid.Empty;
                    var month = data.Month;
                    var year = data.SalaryYear;

                    var existingSalary = await _Salary_DL.SalaryByEmployeeIdandMonth(employeeId, month, year);
                    if (existingSalary != null)
                        await HandleSalaryDeletion(existingSalary, employeeId, month, year);

                    var salary = _mapper.Map<Salary>(data);
                    allSalaries.Add(salary);

                    var details = data.SalaryDetailDtos.Select(dto =>
                    {
                        var detail = _mapper.Map<SalaryDetail>(dto);
                        detail.SalaryID = salary.SalaryID;
                        return detail;
                    }).ToList();
                    allSalaryDetails.AddRange(details);

                    foreach (var loanRecoveryDto in data.SalaryLoanRecoveryDtos)
                    {
                        var loanDetails = await _Salary_DL.LoanPaymentAndDueList(employeeId, loanRecoveryDto.EmployeeLoanRecoveryDto.EmployeeLoanDueId);
                        if (loanDetails == null) continue;

                        foreach (var due in loanDetails.EmployeeLoanDues)
                        {
                            if (loanDetails.Balance > 0 && due.InstallmentAmountDue > 0 &&
                                due.DueDate?.ToString("MMMM") == month && due.DueDate?.ToString("yyyy") == year)
                            {
                                var recovery = _mapper.Map<EmployeeLoanRecovery>(loanRecoveryDto.EmployeeLoanRecoveryDto);
                                recovery.EmployeeLoanDueId = due.EmployeeLoanDueId;

                                var newBalance = loanDetails.Balance - recovery.AmountRecovered;
                                await _Salary_DL.UpdateLoanColumns(loanDetails.EmployeeLoanPaymentId, due.EmployeeLoanDueId, newBalance ?? 0, recovery.Remarks);

                                allEmployeeLoanRecoveries.Add(recovery);

                                var salaryLoanRecovery = _mapper.Map<SalaryLoanRecovery>(loanRecoveryDto);
                                salaryLoanRecovery.EmployeeLoanRecoveryId = recovery.EmployeeLoanRecoveryId;
                                salaryLoanRecovery.SalaryID = salary.SalaryID;
                                allSalaryLoanRecoveries.Add(salaryLoanRecovery);
                            }
                        }
                    }

                    await HandleTDSDeductionAsync(
                         data,
                         employeeId,
                         month,
                         year
                      );

                }

                await _Salary_DL.SaveSalaryBulk(allSalaries, allSalaryDetails, allEmployeeLoanRecoveries, allSalaryLoanRecoveries);
                
                // Update salary summary for each unique month/year combination
                var uniqueMonthYears = allSalaries
                    .Where(s => !string.IsNullOrEmpty(s.Month) && !string.IsNullOrEmpty(s.SalaryYear))
                    .Select(s => new { s.Month, s.SalaryYear })
                    .Distinct()
                    .ToList();

                foreach (var monthYear in uniqueMonthYears)
                {
                    try
                    {
                        await _Salary_DL.UpdateOrCreateSalarySummary(monthYear.Month, monthYear.SalaryYear);
                    }
                    catch (Exception ex)
                    {
                        Log.Warning(ex, "Failed to update salary summary for Month: {Month}, Year: {Year}", monthYear.Month, monthYear.SalaryYear);
                    }
                }

                await _Salary_DL.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _Salary_DL.RollbackTransactionAsync();
                salaryResponse.IsSuccessSalaryResponse = false;
                salaryResponse.Errors.Add(("Bulk salary creation failed. " + ex.Message) as string);
            }

            return salaryResponse;
        }



        public async Task HandleSalaryDeletion(Salary existingSalary, Guid employeeId, string month, string year)
        {
            await _Salary_DL.DeleteSalary(existingSalary.SalaryID);
            Log.Information("Deleted existing Salary and related records for SalaryID: {SalaryID}", existingSalary.SalaryID);

            foreach (var recovery in existingSalary.SalaryLoanRecoveries)
            {
                Log.Information("Deleting existing Salary for Employee ID: {EmployeeId}, Month: {Month}, Year: {Year}", employeeId, month, year);

                var loanDetails = await _Salary_DL.LoanPaymentAndDueListforDelete(recovery.EmployeeLoanRecovery.EmployeeLoanDueId, employeeId, month, year);

                if (loanDetails != null)
                {
                    var totalBalance = loanDetails.Balance;
                    var revertBalance = totalBalance + recovery.EmployeeLoanRecovery.AmountRecovered;

                    await _Salary_DL.UpdateColumnLoanPayment(loanDetails.EmployeeLoanPaymentId, revertBalance);

                    foreach (var due in loanDetails.EmployeeLoanDues)
                    {
                        await _Salary_DL.UpdateColumnLoanDue(due.EmployeeLoanDueId, "Unpaid");
                        if (revertBalance != 0)
                        {
                            var LoanStatus = "Open";
                            await _Salary_DL.UpdateColumnLoanPaymentStatus(loanDetails.EmployeeLoanPaymentId, LoanStatus);
                        }
                    }
                }

                await _Salary_DL.DeleteEmployeeLoanRecoverySalary(recovery.EmployeeLoanRecoveryId);
            }
        }


        private async Task HandleTDSDeductionAsync(
    SalarySecondDto salaryDto,
    Guid employeeId,
    string month,
    string year)
        {
            var tdsPayHeadId = await _Salary_DL.GetPayHeadIdByNameAsync("TDS");
            if (tdsPayHeadId == null || tdsPayHeadId == Guid.Empty)
                return;

            // 1️⃣ Check TDS PayHead in Salary Details

            var tdsDetail = salaryDto.SalaryDetailDtos
      .FirstOrDefault(x =>
          x.PayHeadId == _tdsPayHeadId &&
          x.Amount > 0);


            if (tdsDetail == null || tdsDetail.Amount <= 0)
                return;

            // 2️⃣ Convert Month + Year → yyyy-MM-01
            var salaryMonthDate = new DateTime(
                int.Parse(year),
                DateTime.ParseExact(month, "MMMM", CultureInfo.InvariantCulture).Month,
                1
            );

            // 3️⃣ Get active TDS Header
            var tdsHeader = await _Salary_DL.GetActiveTDSHeaderAsync(
                employeeId,
                salaryDto.UtilityFinancialYearId);

            if (tdsHeader == null || tdsHeader.BalanceTaxAmount <= 0)
                return;

            // 4️⃣ Get schedule for month
            var tdsSchedule = await _Salary_DL.GetTDSScheduleByMonthAsync(
                tdsHeader.EmployeeTDSHeaderID,
                salaryMonthDate);

            if (tdsSchedule == null || tdsSchedule.TDSStatus == "Paid")
                return;

            // 5️⃣ Validate deduction amount
            var deductionAmount = tdsDetail.Amount;

            if (deductionAmount > tdsHeader.BalanceTaxAmount)
                return;

            // 6️⃣ Update Schedule
            tdsSchedule.TDSStatus = "Paid";
            tdsSchedule.TaxDeduction = deductionAmount;
            tdsSchedule.ModifiedDate = DateTime.UtcNow;
            tdsSchedule.ModifiedBy = "System";

            // 7️⃣ Update Header Balance
            tdsHeader.BalanceTaxAmount -= deductionAmount;
            tdsHeader.ModifiedDate = DateTime.UtcNow;
            tdsHeader.ModifiedBy = "System";

            await _Salary_DL.UpdateTDSScheduleAsync(tdsSchedule);
            await _Salary_DL.UpdateTDSHeaderAsync(tdsHeader);
        }



        //--------------------------------------------------------------------------------------------------tem code end ---------------------------------------------------//


        public async Task<SalaryResponse> SalaryBulkUpdate(SalaryBulkUpdateDto salaryBulkUpdateDto)
        {
            var salaryResponse = new SalaryResponse
            {
                Errors = new List<string>(),
                IsSuccessSalaryResponse = true // Default to true, set to false if any errors occur
            };

            foreach (var salaryUpdateDto in salaryBulkUpdateDto.SalaryUpdateDtos)
            {
                var salary = _mapper.Map<Salary>(salaryUpdateDto);
                var guidSalaryId = salary.SalaryID;
                var salaryDetail = await _Salary_DL.SalaryById(guidSalaryId);

                if (salaryDetail.EmployeeAttendanceId == salaryUpdateDto.EmployeeAttendanceDto.EmployeeAttendanceId)
                {
                    var employeeAttendanceUpdate = _mapper.Map<EmployeeAttendance>(salaryUpdateDto.EmployeeAttendanceDto);
                    var employeeAttendanceUpdateResult = await _Salary_DL.SalaryEmployeeAttendanceUpdate(employeeAttendanceUpdate);

                    if (employeeAttendanceUpdateResult == null)
                    {
                        salaryResponse.Errors = salaryResponse.Errors.Append($"Failed to update Employee Attendance for Salary ID: {guidSalaryId}").ToList();
                        salaryResponse.IsSuccessSalaryResponse = false;
                        continue;
                    }
                }

                var salaryDetailList = _mapper.Map<List<SalaryDetail>>(salaryUpdateDto.SalaryDetailDtos);
                var salaryLoanRecoveryList = _mapper.Map<List<SalaryLoanRecovery>>(salaryUpdateDto.SalaryLoanRecoveryDtos);

                salary.EmployeeAttendanceId = salaryUpdateDto.EmployeeAttendanceDto.EmployeeAttendanceId;
                var resultsalary = await _Salary_DL.SalaryUpdate(salary);
                var resultSalaryDetail = await _Salary_DL.SalaryUpdate(salaryDetailList);
                var resultSalaryLoanRecovery = await _Salary_DL.SalaryUpdate(salaryLoanRecoveryList);

                if (resultsalary == null || resultSalaryDetail == null || resultSalaryLoanRecovery == null)
                {
                    salaryResponse.Errors = salaryResponse.Errors.Append($"Failed to update Salary, Salary Details, or Loan Recovery for Salary ID: {guidSalaryId}").ToList();
                    salaryResponse.IsSuccessSalaryResponse = false;
                }
            }

            return salaryResponse;
        }




        //salaryFreezing.................x......................x...............................x............................x............................x............................x

        public async Task<SalaryFreezingResponseDto> CreateSalaryFreezing(SalaryFreezingDto salaryFreezingDto)
        {
            var salaryFreezing = _mapper.Map<SalaryFreezing>(salaryFreezingDto);
            var result = await _Salary_DL.CreateSalaryFreezing(salaryFreezing);
            SalaryFreezingResponseDto salaryFreezingResponseDto = new SalaryFreezingResponseDto();
            if (result != null)
            {
                salaryFreezingResponseDto.IsSuccessfulSalaryFreezing = true;
            }
            else
            {
                salaryFreezingResponseDto.Errors = new List<string>();
            }
            return salaryFreezingResponseDto;

        }

        public List<SalaryFreezingFieldDto> SalaryFreezingList()
        {
            List<SalaryFreezing> Datafromdb = _Salary_DL.SalaryFreezingList();
            List<SalaryFreezingFieldDto> salaryFreezingFieldDtos = _mapper.Map<List<SalaryFreezingFieldDto>>(Datafromdb);
            return salaryFreezingFieldDtos;
        }

        public async Task<SalaryFreezingFieldDto> SalaryFreezingById(Guid guidSalaryFreezingId)
        {
            var Datarequest = await _Salary_DL.SalaryFreezingById(guidSalaryFreezingId);
            SalaryFreezingFieldDto salaryFreezingFieldDto = _mapper.Map<SalaryFreezingFieldDto>(Datarequest);
            return salaryFreezingFieldDto;
        }

        public async Task<SalaryFreezingResponseDto> SalaryFreezingUpdate(SalaryFreezingDto salaryFreezingDto)
        {
            SalaryFreezing salaryFreezing = _mapper.Map<SalaryFreezing>(salaryFreezingDto);

            var result = await _Salary_DL.SalaryFreezingUpdate(salaryFreezing);
            SalaryFreezingResponseDto salaryFreezingResponseDto = new SalaryFreezingResponseDto();
            if (result != null)
            {
                salaryFreezingResponseDto.IsSuccessfulSalaryFreezing = true;
            }
            else
            {
                salaryFreezingResponseDto.Errors = new List<string>();
            }
            return salaryFreezingResponseDto;
        }

        public async Task<bool> DeleteSalaryFreezing(Guid guidSalaryFreezingId)
        {
            var SalaryToDelet = await _Salary_DL.DeleteSalaryFreezing(guidSalaryFreezingId);
            return SalaryToDelet != null;


        }


        public async Task<List<SalaryAdviceDto>> GetPaymentAdviceReport(string type, string month, string salaryYear)
        {
            var salaries = await _Salary_DL.PaymentAdviceReport(type, month, salaryYear);

            int year = int.Parse(salaryYear);
            int monthNum = GetMonthNumber(month);

            // Step 2: Extract Employee IDs
            var employeeIds = salaries.Select(s => s.EmployeeId).Distinct().ToList();

            // Step 3: Get Loan Payments for the employees in given month & year
            var employeeLoanPayments = await _Salary_DL.GetLoanPaymentsAsync(employeeIds, monthNum, year);

            var salaryDtos = salaries.Select(s =>
            {
                var empLoanPayments = employeeLoanPayments
                    .Where(lp => lp.EmployeeId == s.EmployeeId)
                    .ToList();

                var latestPaymentDate = empLoanPayments
                    .OrderByDescending(lp => lp.DateofPayment)
                    .Select(lp => lp.DateofPayment)
                    .FirstOrDefault();

                var totalLoanAmount = empLoanPayments.Sum(lp => lp.LoanAmount);


                return new SalaryAdviceDto
                {
                    SalaryID = s.SalaryID,
                    EmployeeId = s.EmployeeId,
                    EmployeeFirstName = s.EmployeeBasicDetail?.EmployeeFirstName,
                    EmployeeMiddleName = s.EmployeeBasicDetail?.EmployeeMiddleName,
                    EmployeeLastName = s.EmployeeBasicDetail?.EmployeeLastName,
                    BranchName = s.CompanyBranch?.CompanyBranchName,
                    CurrencyName = s.CompanyBranch?.Currency?.CurrencyName,
                    PaymentDuration = $"1 {month} to {DateTime.DaysInMonth(year, monthNum)} {month}",
                    MonthlySalaryNetAmount = s.MonthlySalaryNetAmount,

                    DateofPayment = latestPaymentDate,
                    LoanAmount = totalLoanAmount,
                    TotalSalary = (s.MonthlySalaryNetAmount ?? 0) + totalLoanAmount,

                    AccountHolderName = s.EmployeeBankDetail?.AccountHolderName,
                    IBANNumber = s.EmployeeBankDetail?.IBANNumber,
                    AccountNumber = s.EmployeeBankDetail?.AccountNumber,
                    Ifsccode = s.EmployeeBankDetail?.Ifsccode,

                    DisplayAccountNumber = s.CompanyBranch?.Currency?.CurrencyName?.Trim() == "Indian Rupee"
                        ? s.EmployeeBankDetail?.AccountNumber
                        : (s.CompanyBranch?.Currency?.CurrencyName?.Trim() == "UAE Dirhams (AED)"
                            ? s.EmployeeBankDetail?.IBANNumber
                            : string.Empty),

                    DisplayIfscOrBlank = s.CompanyBranch?.Currency?.CurrencyName?.Trim() == "Indian Rupee"
                        ? s.EmployeeBankDetail?.Ifsccode
                        : string.Empty
                };
            }).ToList();


            return salaryDtos;
        }

        private int GetMonthNumber(string monthName)
        {
            return DateTime.ParseExact(monthName, "MMMM", CultureInfo.InvariantCulture).Month;
        }



        public async Task<EmployeeCtcAttendanceResponseDto> GetEmployeeCtcAndAttendance(Guid employeeId, string month, string year)
        {
            var employeeData = await _Salary_DL.GetEmployeeCtcAndAttendance(employeeId, month, year);

            if (employeeData == null)
                return null;

            var result = _mapper.Map<EmployeeCtcAttendanceResponseDto>(employeeData);

            // Filter EmployeeCtcs to only include records with status = 1
            if (result != null && result.EmployeeCtcs != null)
            {
                result.EmployeeCtcs = result.EmployeeCtcs.Where(ctc => ctc.Status == 1).ToList();
            }

            // Calculate monthly salary amounts for each payhead based on CTC and attendance
            if (result != null && result.EmployeeAttendances != null && result.EmployeeAttendances.Any())
            {
                var attendance = result.EmployeeAttendances.First();
                decimal? totalDaysPayable = attendance.TotalDaysPayable;
                decimal? workingDays = attendance.WorkingDays;

                // Calculate salary amount for each CTC payhead
                if (result.EmployeeCtcs != null)
                {
                    foreach (var ctc in result.EmployeeCtcs)
                    {
                        if (ctc.employeeCtcDetailRequestDtos != null)
                        {
                            foreach (var payhead in ctc.employeeCtcDetailRequestDtos)
                            {
                                // Set CTC amount (annual)
                                payhead.CtcAmount = payhead.Value;

                                // Calculate monthly salary amount based on attendance
                                if (workingDays.HasValue && workingDays.Value > 0 && totalDaysPayable.HasValue)
                                {
                                    // Monthly salary = (Annual CTC / 12) * (TotalDaysPayable / WorkingDays)
                                    decimal monthlyCtcAmount = payhead.Value / 12;
                                    payhead.SalaryAmount = monthlyCtcAmount * (totalDaysPayable.Value / workingDays.Value);
                                }
                                else
                                {
                                    // If no working days, use simple monthly calculation
                                    payhead.SalaryAmount = payhead.Value / 12;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                // If no attendance data, still set CTC amount and calculate basic monthly salary
                if (result != null && result.EmployeeCtcs != null)
                {
                    foreach (var ctc in result.EmployeeCtcs)
                    {
                        if (ctc.employeeCtcDetailRequestDtos != null)
                        {
                            foreach (var payhead in ctc.employeeCtcDetailRequestDtos)
                            {
                                payhead.CtcAmount = payhead.Value;
                                payhead.SalaryAmount = payhead.Value / 12;
                            }
                        }
                    }
                }
            }

            return result;
        }

        public async Task<bool> UpdateEmployeeCtcAndAttendance(EmployeeCtcAttendanceResponseDto dto)
        {
            // Map DTO to Model
            var model = _mapper.Map<EmployeeCtcAttendanceUpdate>(dto);

            // Call DL method
            var result = await _Salary_DL.UpdateEmployeeCtcAndAttendance(model);

            return result;
        }

        public async Task<List<MonthYearDTO>> GetDistinctMonths()
        {
            return await _Salary_DL.GetDistinctMonths();
        }

        public async Task<List<EmployeeIdCodeDto>> GetEmployeesByMonth(string month)
        {
            var employees = await _Salary_DL.GetEmployeesByMonth(month);
            var employeeDtos = employees.Select(e => new EmployeeIdCodeDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode
            }).ToList();

            return employeeDtos;
        }

        public async Task<List<ActiveSalaryRecordDto>> GetActiveSalaryRecords(Guid employeeId, string month, string year)
        {
            var salaries = await _Salary_DL.GetActiveSalaryRecords(employeeId, month, year);
            
            var salaryDtos = salaries.Select(s => new ActiveSalaryRecordDto
            {
                SalaryID = s.SalaryID,
                EmployeeId = s.EmployeeId,
                UtilityFinancialYearId = s.UtilityFinancialYearId,
                Month = s.Month,
                SalaryYear = s.SalaryYear,
                MonthlySalaryAmount = s.MonthlySalaryAmount,
                MonthlySalaryDeduction = s.MonthlySalaryDeduction,
                MonthlySalaryNetAmount = s.MonthlySalaryNetAmount,
                TotalSalary = s.TotalSalary,
                BranchId = s.BranchId,
                EmployeeAttendanceId = s.EmployeeAttendanceId,
                EmployeeBankDetailId = s.EmployeeBankDetailId,
                MinimumWagesCategoryId = s.MinimumWagesCategoryId,
                SalaryDetails = s.SalaryDetails != null ? s.SalaryDetails.Select(sd => new ActiveSalaryDetailDto
                {
                    SalaryDetailId = sd.SalaryDetailId,
                    SalaryID = sd.SalaryID,
                    PayHeadId = sd.PayHeadId,
                    Amount = sd.Amount,
                    EmployeeCtcDetailId = sd.EmployeeCtcDetailId,
                    PayHeadName = sd.PayHead?.PayHeadName,
                    PayHeadDisplayName = sd.PayHead?.PayHeadDisplayName,
                    PayHeadType = sd.PayHead?.PayHeadType
                }).ToList() : new List<ActiveSalaryDetailDto>(),
                SalaryLoanRecoveries = s.SalaryLoanRecoveries != null ? s.SalaryLoanRecoveries.Select(slr => new ActiveSalaryLoanRecoveryDto
                {
                    SalaryLoanRecoveryId = slr.SalaryLoanRecoveryId,
                    EmployeeLoanRecoveryId = slr.EmployeeLoanRecoveryId,
                    SalaryID = slr.SalaryID
                }).ToList() : new List<ActiveSalaryLoanRecoveryDto>()
            }).ToList();

            return salaryDtos;
        }

        public async Task<SalarySummaryDto> GetSalarySummary(string month, string year)
        {
            var summary = await _Salary_DL.GetSalarySummaryByMonth(month, year);
            
            if (summary == null)
            {
                // If summary doesn't exist, create/update it from current salary data
                summary = await _Salary_DL.UpdateOrCreateSalarySummary(month, year);
            }

            if (summary == null)
            {
                return null;
            }

            return new SalarySummaryDto
            {
                SalarySummaryId = summary.SalarySummaryId,
                Month = summary.Month,
                SalaryYear = summary.SalaryYear,
                TotalFixedSalaryAmount = summary.TotalFixedSalaryAmount,
                TotalGrossSalary = summary.TotalGrossSalary,
                TotalDeductions = summary.TotalDeductions,
                TotalNetSalary = summary.TotalNetSalary,
                TotalEarnedSalaryAmount = summary.TotalEarnedSalaryAmount,
                TotalEmployeesProcessed = summary.TotalEmployeesProcessed,
                PayRunDate = summary.PayRunDate
            };
        }










    }
}
