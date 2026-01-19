using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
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
        private readonly ILogger<Loan_BL> _logger;
        private readonly ISalary_DL _Salary_DL;
        public Loan_BL(ILoan_DL Loan_DL, IMapper mapper , ILogger<Loan_BL> logger , ISalary_DL Salary_DL)
        {
            _Loan_DL = Loan_DL;
            _mapper = mapper;
            _logger = logger;
            _Salary_DL = Salary_DL;

        }
        
        public async Task<LoanResponse> CreateLoanComman(EmployeeLoanPaymentDto obj_EmployeeLoanPaymentDto)
        {
            var employeeLoanPayment = _mapper.Map<EmployeeLoanPayment>(obj_EmployeeLoanPaymentDto);

            var resultemployeeLoanPayment = await _Loan_DL.CreateLoanComman(employeeLoanPayment);

            foreach (var dueDto in obj_EmployeeLoanPaymentDto.EmployeeLoanDueFieldDtos)
            {
                var employeeLoanDue = _mapper.Map<EmployeeLoanDue>(dueDto);
                employeeLoanDue.EmployeeLoanPayementId = resultemployeeLoanPayment.EmployeeLoanPaymentId;

                var resultloemployeeLoanDue = await _Loan_DL.CreateLoanComman(employeeLoanDue);

            }

            LoanResponse loanResponse = new LoanResponse();
            if (resultemployeeLoanPayment != null )
            {
                loanResponse.IsSuccessfulLoan = true;
            }
            else
            {
                loanResponse.Errors = new List<string>();
            }
            return loanResponse;

        }


        //public async Task<LoanResponse> LoanUpdateComman(EmployeeLoanPaymentDto employeeLoanPaymentDto)
        //{
        //    var employeeLoanPayment = _mapper.Map<EmployeeLoanPayment>(employeeLoanPaymentDto);
        //    var resultemployeeLoanPayment = await _Loan_DL.LoanUpdateComman(employeeLoanPayment);
        //    var EmployeeLoanPaymentId = resultemployeeLoanPayment.EmployeeLoanPaymentId;

        //    var existingLoanPayment = await _Loan_DL.EmployeeLoanPaymentByID(EmployeeLoanPaymentId);
        //    var existingDues = existingLoanPayment.EmployeeLoanDues.ToList();

        //    foreach (var dueDto in employeeLoanPaymentDto.EmployeeLoanDueFieldDtos)
        //    {
        //        var employeeLoanDue = _mapper.Map<EmployeeLoanDue>(dueDto);
        //        employeeLoanDue.EmployeeLoanPayementId = resultemployeeLoanPayment.EmployeeLoanPaymentId;

        //        var existingDuedata = existingDues.FirstOrDefault(x => x.EmployeeLoanDueId == dueDto.EmployeeLoanDueId);

        //        if (existingDuedata != null)
        //        {
        //            _mapper.Map(dueDto, existingDuedata);
        //            await _Loan_DL.LoanUpdateComman(existingDuedata);
        //        }
        //        else
        //        {
        //            await _Loan_DL.CreateLoanComman(employeeLoanDue);
        //        }
        //    }
        //    foreach (var existingDue in existingDues)
        //    {
        //        if (!employeeLoanPaymentDto.EmployeeLoanDueFieldDtos.Any(d => d.EmployeeLoanDueId == existingDue.EmployeeLoanDueId))
        //        {
        //            await _Loan_DL.LoanDeleteComman(existingDue.EmployeeLoanDueId);
        //        }
        //    }

        //    LoanResponse loanResponse = new LoanResponse();
        //    loanResponse.IsSuccessfulLoan = resultemployeeLoanPayment != null;

        //    return loanResponse;
        //}

        // Business Layer
        public async Task<LoanResponse> LoanUpdateComman(EmployeeLoanPaymentDto employeeLoanPaymentDto)
        {
            var loanResponse = new LoanResponse();

            var employeeLoanPayment = _mapper.Map<EmployeeLoanPayment>(employeeLoanPaymentDto);

            // Update the main EmployeeLoanPayment
            var updatedLoanPayment = await _Loan_DL.LoanUpdateComman(employeeLoanPayment);

            // Get existing dues from DB
            var existingLoanPayment = await _Loan_DL.EmployeeLoanPaymentByID(updatedLoanPayment.EmployeeLoanPaymentId);
            var existingDues = existingLoanPayment.EmployeeLoanDues.ToList();

            var duesToUpdate = new List<EmployeeLoanDue>();
            var duesToCreate = new List<EmployeeLoanDue>();
            var duesToDeleteIds = existingDues.Select(d => d.EmployeeLoanDueId).ToList();

            foreach (var dueDto in employeeLoanPaymentDto.EmployeeLoanDueFieldDtos)
            {
                var existingDue = existingDues.FirstOrDefault(x => x.EmployeeLoanDueId == dueDto.EmployeeLoanDueId);
                if (existingDue != null)
                {
                    // Map DTO onto the existing entity but avoid remapping IDs or navigation properties
                    _mapper.Map(dueDto, existingDue);
                    duesToUpdate.Add(existingDue);
                    duesToDeleteIds.Remove(existingDue.EmployeeLoanDueId); // Mark as not to delete
                }
                else
                {
                    var newDue = _mapper.Map<EmployeeLoanDue>(dueDto);
                    newDue.EmployeeLoanPayementId = updatedLoanPayment.EmployeeLoanPaymentId;
                    duesToCreate.Add(newDue);
                }
            }

            // Process updates, creates, and deletes in batch or iteratively
            foreach (var due in duesToUpdate)
            {
                await _Loan_DL.LoanUpdateComman(due);
            }

            foreach (var due in duesToCreate)
            {
                await _Loan_DL.CreateLoanComman(due);
            }

            foreach (var dueId in duesToDeleteIds)
            {
                await _Loan_DL.LoanDeleteComman(dueId);
            }

            loanResponse.IsSuccessfulLoan = updatedLoanPayment != null;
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

        public List<LoanFieldResponse> LoanListByBranchId(Guid branchId)
        {
            List<Loan> Loanfromdb = _Loan_DL.LoanListByBranchId(branchId);
            List<LoanFieldResponse> loanFieldResponses = _mapper.Map<List<LoanFieldResponse>>(Loanfromdb);
            
            // Filter PayHeadGroupMappings to only include those mapped to the specific branch
            foreach (var loanResponse in loanFieldResponses)
            {
                if (loanResponse.PayHead?.PayHeadGroup?.PayHeadGroupMappings != null)
                {
                    loanResponse.PayHead.PayHeadGroup.PayHeadGroupMappings = 
                        loanResponse.PayHead.PayHeadGroup.PayHeadGroupMappings
                            .Where(m => m.CompanyBranchId == branchId && m.Status == 1)
                            .ToList();
                }
            }
            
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

        public List<EmployeeLoanPaymentFieldResponse> EmployeeLoanPaymnetList()
        {
            List<EmployeeLoanPayment> EemployeeLoanRecoveryfromdb = _Loan_DL.EmployeeLoanPaymnetList();
            List<EmployeeLoanPaymentFieldResponse> employeeLoanPaymentFieldResponses = _mapper.Map<List<EmployeeLoanPaymentFieldResponse>>(EemployeeLoanRecoveryfromdb);
            return employeeLoanPaymentFieldResponses;
        }


        public async Task<List<EmployeeLoanPaymentFieldResponse>> EmployeeLoanPaymentListByEmployeeID(Guid EmployeeID)
        {
            List<EmployeeLoanPayment> EemployeeLoanRecoveryfromdb = await _Loan_DL.EmployeeLoanPaymentListByEmployeeID(EmployeeID);
            List<EmployeeLoanPaymentFieldResponse> employeeLoanPaymentFieldResponses = _mapper.Map<List<EmployeeLoanPaymentFieldResponse>>(EemployeeLoanRecoveryfromdb);
            return employeeLoanPaymentFieldResponses;
        }

        public async Task<EmployeeLoanPaymentFieldResponse> EmployeeLoanPaymentByID(Guid guidEmployeeLoanPaymnetId)
        {
            var employeeLoanDueDtosrequest = await _Loan_DL.EmployeeLoanPaymentByID(guidEmployeeLoanPaymnetId);
            EmployeeLoanPaymentFieldResponse employeeLoanPaymentField = _mapper.Map<EmployeeLoanPaymentFieldResponse>(employeeLoanDueDtosrequest);
            return employeeLoanPaymentField;
        }












        public async Task<EmployeeLoanPaymentFieldResponse> EmployeeLoandueByID(Guid EmployeeLoanDueId)
        {
            var employeeLoanDueDtosrequest = await _Loan_DL.EmployeeLoandueByID( EmployeeLoanDueId);
            EmployeeLoanPaymentFieldResponse employeeLoanPaymentField = _mapper.Map<EmployeeLoanPaymentFieldResponse>(employeeLoanDueDtosrequest);
            return employeeLoanPaymentField;
        }



        ////EmployeeLoanRecoveryDto..............x..................x...................x.....................x............x



        public async Task<EmployeeLoanRecoveryResponse> CreateEmployeeLoanRecovery(EmployeeLoanRecoveryDto obj_EmployeeLoanRecoveryDto)
        {
            EmployeeLoanRecoveryResponse employeeLoanRecoveryResponse = new EmployeeLoanRecoveryResponse();

            try
            {
                EmployeeLoanPayment payment = null;
                Guid? targetDueId = obj_EmployeeLoanRecoveryDto.EmployeeLoanDueId;

                // 1. Identify which payment record we are working with
                if (targetDueId.HasValue)
                {
                    var dueWithPayment = await _Loan_DL.EmployeeLoandueByID(targetDueId.Value);
                    if (dueWithPayment == null)
                    {
                        employeeLoanRecoveryResponse.Errors = new List<string> { "Invalid EmployeeLoanDueId." };
                        return employeeLoanRecoveryResponse;
                    }
                    payment = await _Loan_DL.EmployeeLoanPaymentByID(dueWithPayment.EmployeeLoanPaymentId);
                }
                else if (obj_EmployeeLoanRecoveryDto.EmployeeLoanPaymentId.HasValue)
                {
                    payment = await _Loan_DL.EmployeeLoanPaymentByID(obj_EmployeeLoanRecoveryDto.EmployeeLoanPaymentId.Value);
                }

                if (payment == null)
                {
                    employeeLoanRecoveryResponse.Errors = new List<string> { "Loan payment record not found. Please provide a valid EmployeeLoanDueId or EmployeeLoanPaymentId." };
                    return employeeLoanRecoveryResponse;
                }

                // Store the PaymentId to use consistently throughout
                var paymentId = payment.EmployeeLoanPaymentId;
                _logger.LogInformation($"Processing loan recovery for PaymentId={paymentId}");

                decimal recoveredAmount = obj_EmployeeLoanRecoveryDto.AmountRecovered;
                decimal oldBalance = payment.Balance ?? 0;
                decimal newBalance = Math.Max(0, oldBalance - recoveredAmount);

                // 2. Map and Create Recovery Record
                var employeeLoanRecovery = _mapper.Map<EmployeeLoanRecovery>(obj_EmployeeLoanRecoveryDto);
                
                // If no DueId provided, link it to the first unpaid due found (as 'extra' payment)
                if (!targetDueId.HasValue)
                {
                    var nextUnpaidDue = payment.EmployeeLoanDues
                        .OrderBy(d => d.DueDate)
                        .FirstOrDefault(d => string.IsNullOrEmpty(d.ModeOfPayment) && (d.Remarks == null || d.Remarks == "Unpaid"));
                    
                    if (nextUnpaidDue != null)
                    {
                        employeeLoanRecovery.EmployeeLoanDueId = nextUnpaidDue.EmployeeLoanDueId;
                        targetDueId = nextUnpaidDue.EmployeeLoanDueId;
                    }
                    else
                    {
                        // Fallback to latest due if all are marked paid but balance exists
                        var latestDue = payment.EmployeeLoanDues.OrderByDescending(d => d.DueDate).FirstOrDefault();
                        if (latestDue != null)
                        {
                            employeeLoanRecovery.EmployeeLoanDueId = latestDue.EmployeeLoanDueId;
                            targetDueId = latestDue.EmployeeLoanDueId;
                        }
                        else
                        {
                            employeeLoanRecoveryResponse.Errors = new List<string> { "No installment schedule found for this loan." };
                            return employeeLoanRecoveryResponse;
                        }
                    }
                }

                // 3. Update/Create Due Logic
                bool isPrepayment = string.Equals(obj_EmployeeLoanRecoveryDto.Remarks, "Prepayment", StringComparison.OrdinalIgnoreCase);

                if (isPrepayment)
                {
                    // Create a separate Ad-Hoc Due for Prepayment
                    // This ensures we don't consume a future scheduled slot (like April) for a payment made today (Jan)
                    var adHocDue = new EmployeeLoanDue
                    {
                        EmployeeLoanDueId = Guid.NewGuid(),
                        EmployeeLoanPayementId = payment.EmployeeLoanPaymentId,
                        InstallmentAmountDue = recoveredAmount,
                        DueDate = DateTime.TryParse(obj_EmployeeLoanRecoveryDto.DateOfReceipt, out DateTime pDate) ? pDate : DateTime.Now,
                        Remarks = obj_EmployeeLoanRecoveryDto.Remarks ?? "Prepayment",
                        ModeOfPayment = obj_EmployeeLoanRecoveryDto.ModeOfPayment,
                        InterestAmountDue = 0
                    };
                    
                    await _Loan_DL.CreateLoanComman(adHocDue);
                    
                    // Link recovery to this new due
                    employeeLoanRecovery.EmployeeLoanDueId = adHocDue.EmployeeLoanDueId;
                }
                else if (targetDueId.HasValue)
                {
                    // Regular EMI: Consumes the target slot
                    var activeDue = payment.EmployeeLoanDues.FirstOrDefault(d => d.EmployeeLoanDueId == targetDueId.Value);
                    if (activeDue != null)
                    {
                        activeDue.ModeOfPayment = obj_EmployeeLoanRecoveryDto.ModeOfPayment;
                        activeDue.Remarks = obj_EmployeeLoanRecoveryDto.Remarks ?? "Paid";
                        activeDue.InstallmentAmountDue = recoveredAmount; // "modify the amount for that particular month"
                        
                        // Update DueDate to Payment Date as requested
                        if (DateTime.TryParse(obj_EmployeeLoanRecoveryDto.DateOfReceipt, out DateTime paymentDate))
                        {
                            activeDue.DueDate = paymentDate;
                        }

                        await _Loan_DL.LoanUpdateComman(activeDue);
                    }
                }

                // 4. Update the Master Loan Balance
                payment.Balance = newBalance;
                if (newBalance == 0)
                {
                    payment.LoanStatus = "Closed";
                }

                // 5. Recalculate future EMIs based on new balance
                // Get a fresh untracked copy to identify what needs to be deleted
                var paymentForDeletion = await _Loan_DL.EmployeeLoanPaymentByID(payment.EmployeeLoanPaymentId);
                
                // Find all "Unpaid" dues after the recovery we just made
                // Filter by Remarks since ModeOfPayment might be set even for unpaid dues
                var futureDues = paymentForDeletion.EmployeeLoanDues
                    .Where(d => d.EmployeeLoanDueId != employeeLoanRecovery.EmployeeLoanDueId 
                             && (string.IsNullOrWhiteSpace(d.Remarks) 
                                 || d.Remarks.Trim().Equals("Unpaid", StringComparison.OrdinalIgnoreCase)))
                    .OrderBy(d => d.DueDate)
                    .ThenBy(d => d.EmployeeLoanDueId)
                    .ToList();

                _logger.LogInformation($"Found {futureDues.Count} future dues to recalculate");

                // Capture future schedule details BEFORE deleting anything
                var futureSchedule = futureDues
                                    .Where(d => d.DueDate.HasValue)
                                    .Select(d => new 
                                    { 
                                        Date = d.DueDate.Value, 
                                        Interest = d.InterestAmountDue ?? 0 
                                    })
                                    .OrderBy(x => x.Date)
                                    .ToList();

                _logger.LogInformation($"Captured {futureSchedule.Count} schedule slots with interest values: {string.Join(", ", futureSchedule.Select(s => s.Interest))}");
                
                // Delete ALL existing future dues using criteria-based SQL
                // Simply delete all Unpaid dues for this payment - the prepayment due has Remarks='Prepayment' so won't be deleted
                
                _logger.LogInformation($"Checking Remarks values for PaymentId={paymentId}");
                
                // Check what exists with exact match
                var countSql = @"
                    SELECT COUNT(*) 
                    FROM EmployeeLoanDues 
                    WHERE EmployeeLoanPayementId = @paymentId 
                    AND Remarks = 'Unpaid'";
                
                var countParams = new[]
                {
                    new Microsoft.Data.SqlClient.SqlParameter("@paymentId", paymentId)
                };
                
                var countResult = await _Loan_DL.ExecuteScalarSql(countSql, countParams);
                _logger.LogInformation($"Found {countResult} records with Remarks='Unpaid' (exact match)");
                
                // Try case-insensitive and trimmed match
                var countSql2 = @"
                    SELECT COUNT(*) 
                    FROM EmployeeLoanDues 
                    WHERE EmployeeLoanPayementId = @paymentId 
                    AND LTRIM(RTRIM(LOWER(Remarks))) = 'unpaid'";
                
                var countParams2 = new[]
                {
                    new Microsoft.Data.SqlClient.SqlParameter("@paymentId", paymentId)
                };
                
                var countResult2 = await _Loan_DL.ExecuteScalarSql(countSql2, countParams2);
                _logger.LogInformation($"Found {countResult2} records with Remarks (case-insensitive, trimmed) matching 'unpaid'");
                
                var deleteSql = @"
                    DELETE FROM EmployeeLoanDues 
                    WHERE EmployeeLoanPayementId = @paymentId 
                    AND LTRIM(RTRIM(LOWER(Remarks))) = 'unpaid'";
                
                var deleteParams = new[]
                {
                    new Microsoft.Data.SqlClient.SqlParameter("@paymentId", paymentId)
                };
                
                var rowsDeleted = await _Loan_DL.ExecuteRawSql(deleteSql, deleteParams);
                _logger.LogInformation($"Deleted {rowsDeleted} future dues using criteria-based delete");

                // Update the Master Loan Balance
                payment.Balance = newBalance;
                if (newBalance == 0)
                {
                    payment.LoanStatus = "Closed";
                }
                
                await _Loan_DL.LoanUpdateComman(payment);

                // Generate New Schedule
                if (newBalance > 0)
                {
                    decimal standardInstallment = payment.InstallmentAmount;
                    decimal remainingToDistribute = newBalance;
                    int scheduleIndex = 0;
                    int createdCount = 0;
                    
                    DateTime lastDate = futureSchedule.Any() ? futureSchedule.Last().Date : DateTime.Now;

                    // Fallback date logic
                    if (!futureSchedule.Any() && targetDueId.HasValue)
                    {
                         var activeDue = payment.EmployeeLoanDues.FirstOrDefault(d => d.EmployeeLoanDueId == targetDueId.Value);
                         if (activeDue != null && activeDue.DueDate.HasValue) 
                         {
                             lastDate = activeDue.DueDate.Value;
                         }
                    }

                    while (remainingToDistribute > 0)
                    {
                        decimal amountForThisDue = Math.Min(remainingToDistribute, standardInstallment);
                        
                        // Determine Date & Interest
                        DateTime dueDate;
                        decimal interestForThisDue = 0;

                        if (scheduleIndex < futureSchedule.Count)
                        {
                            // Map to existing slot
                            var slot = futureSchedule[scheduleIndex];
                            dueDate = slot.Date;
                            interestForThisDue = slot.Interest;
                        }
                        else
                        {
                            // Extend schedule
                            dueDate = lastDate.AddMonths(1);
                            lastDate = dueDate; 
                            interestForThisDue = 0; 
                        }

                        var newDue = new EmployeeLoanDue
                        {
                            EmployeeLoanDueId = Guid.NewGuid(),
                            EmployeeLoanPayementId = payment.EmployeeLoanPaymentId,
                            InstallmentAmountDue = amountForThisDue,
                            DueDate = dueDate,
                            InterestAmountDue = interestForThisDue,
                            Remarks = "Unpaid",
                            ModeOfPayment = null
                        };

                        await _Loan_DL.CreateLoanComman(newDue);
                        createdCount++;

                        remainingToDistribute -= amountForThisDue;
                        scheduleIndex++;
                    }
                    
                    _logger.LogInformation($"Created {createdCount} new dues");
                }

                var result = await _Loan_DL.CreateEmployeeLoanRecovery(employeeLoanRecovery);

                if (result != null)
                {
                    employeeLoanRecoveryResponse.IsSuccessfulEmployeeLoanRecoveryResponse = true;
                }
            }
            catch (Exception ex)
            {
                employeeLoanRecoveryResponse.Errors = new List<string> { ex.Message };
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


        public async Task<EmployeeLoanRecoveryFieldResponse> EmployeeLoanRecoverydueById(Guid guiddueid)
        {
            var employeeLoanRecoveryDtosrequest = await _Loan_DL.EmployeeLoanRecoverydueById(guiddueid);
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


        ///Requestloan----------------------------------------
        public async Task<EmployeeLoanPaymentResponse> CreateEmployeeLoanRequest(EmployeeloanReqestDto Requestdto)
        {
            var employeeLoanPayment = _mapper.Map<EmployeeLoanRequest>(Requestdto);
            var result = await _Loan_DL.CreateEmployeeLoanrequest(employeeLoanPayment);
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


        public List<EmployeeloanResponseDto> EmployeeLoanRequestList()
        {
            List<EmployeeLoanRequest> employeeLoanRequestsFromDb = _Loan_DL.EmployeeLoanrequestList();
            List<EmployeeloanResponseDto> employeeLoanResponseDtos =_mapper.Map<List<EmployeeloanResponseDto>>(employeeLoanRequestsFromDb);

            return employeeLoanResponseDtos;
        }


        public List<EmployeeloanResponseDto> EmployeeLoanrequestListByEmployeeID(Guid EmployeeID)
        {
            List<EmployeeLoanRequest> employeeLoanRequestsFromDb = _Loan_DL.EmployeeLoanrequestListByEmployeeID(EmployeeID);
            List<EmployeeloanResponseDto> employeeLoanResponseDtos = _mapper.Map<List<EmployeeloanResponseDto>>(employeeLoanRequestsFromDb);

            return employeeLoanResponseDtos;
        }




        public async Task<bool> UpdateLoanRequestStatusAsync(Guid id, string? status)
        {
            return await _Loan_DL.UpdateColumnLoanRequest(id, status);
        }


        public async Task<List<EmployeeloanResponseDto>> GetLoanRequestsByManagerIdAsync(Guid managerId)
        {
            List<EmployeeLoanRequest> employeeLoanRequestsFromDb = await _Loan_DL.GetLoanRequestsByManagerIdAsync(managerId);
            List<EmployeeloanResponseDto> employeeLoanResponseDtos = _mapper.Map<List<EmployeeloanResponseDto>>(employeeLoanRequestsFromDb);

            return employeeLoanResponseDtos;
        }



        public async Task<EmployeeloanResponseDto> GetLoanRequestByIdAsync(Guid requestId)
        {
            var employeeLoanRequestFromDb = await _Loan_DL.GetLoanRequestByIdAsync(requestId);

            var employeeLoanResponseDto = _mapper.Map<EmployeeloanResponseDto>(employeeLoanRequestFromDb);

            return employeeLoanResponseDto;
        }



        public async Task<List<EmployeeloanResponseDto>> GetAllLoanAction()
        {
            List<EmployeeLoanRequest> employeeLoanRequestsFromDb = await _Loan_DL.GetAllLoanAction();
            List<EmployeeloanResponseDto> employeeLoanResponseDtos = _mapper.Map<List<EmployeeloanResponseDto>>(employeeLoanRequestsFromDb);

            return employeeLoanResponseDtos;
        }




    }
}
