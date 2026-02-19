using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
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
    public class Tax_BL : ITax_BL
    {

        private readonly ITax_DL _Tax_DL;
        private readonly IMapper _mapper;
        private readonly ISalary_DL _Salary_DL;

        public Tax_BL(ITax_DL Tax_DL, IMapper mapper , ISalary_DL salary_DL)
        {
            _Tax_DL = Tax_DL;
            _mapper = mapper;
            _Salary_DL = salary_DL;
        }
        //........................................x.............................................x......................................x........................................x........................x
        public async Task<ProfessionalTaxResponse> CreateTDSStandardDeduction(TDSStandardDeductionDto obj_ProfessionalTax)
        {
            var professionalTax = _mapper.Map<TDSStandardDeduction>(obj_ProfessionalTax);
            var result = await _Tax_DL.CreateTDSStandardDeduction(professionalTax);
            ProfessionalTaxResponse professionalTaxResponse = new ProfessionalTaxResponse();
            if (result != null)
            {
                professionalTaxResponse.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                professionalTaxResponse.Errors = new List<string>();
            }
            return professionalTaxResponse;

        }

        public List<TDSStandardDeductionDto> TDSStandardDeductionList()
        {
            List<TDSStandardDeduction> ProfessionalTaxfromdb = _Tax_DL.TDSStandardDeductionList();
            List<TDSStandardDeductionDto> professionalTaxDtos = _mapper.Map<List<TDSStandardDeductionDto>>(ProfessionalTaxfromdb);
            return professionalTaxDtos;
        }

        public async Task<TDSStandardDeductionDto> TDSStandardDeductionListById(Guid TDSStandardDeductionID)
        {
            var ProfessionalTaxrequest = await _Tax_DL.TDSStandardDeductionListById(TDSStandardDeductionID);
            TDSStandardDeductionDto professionalTaxDto = _mapper.Map<TDSStandardDeductionDto>(ProfessionalTaxrequest);
            return professionalTaxDto;
        }

        public async Task<ProfessionalTaxResponse> TDSStandardDeductionUpdate(TDSStandardDeductionDto professionalTaxDto)
        {
            TDSStandardDeduction professionalTax = _mapper.Map<TDSStandardDeduction>(professionalTaxDto);

            var result = await _Tax_DL.TDSStandardDeductionUpdate(professionalTax);
            ProfessionalTaxResponse professionalTaxResponse = new ProfessionalTaxResponse();
            if (result != null)
            {
                professionalTaxResponse.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                professionalTaxResponse.Errors = new List<string>();
            }
            return professionalTaxResponse;
        }


        public async Task<List<TdsStandardDeductionResponseDto>> GetActiveTdsStandardDeductionsAsync()
        {
            var data = await _Tax_DL.GetActiveStandardDeductionsWithSlabsAsync();

            return data.Select(sd => new TdsStandardDeductionResponseDto
            {
                TDSStandardDeductionID = sd.TDSStandardDeductionID,
                StandardDeductionAmount = sd.StandardDeductionAmount,
                EffectiveDate = sd.EffectiveDate,

                Slabs = sd.TDSSlabsSettings
                    .Where(s => s.Status == 1)
                    .OrderBy(s => s.MinAmount)
                    .Select(s => new TDSSlabsSettingDto
                    {
                        TDSSlabsSettingID = s.TDSSlabsSettingID,
                        MinAmount = s.MinAmount,
                        MaxAmount = s.MaxAmount,
                        Rate = s.Rate
                    }).ToList()
            }).ToList();
        }




        //......................................x..................................x...............................x................................x......................................x

        public async Task<ProfessionalTaxResponse> CreateTDSSlabsSetting(TDSSlabsSettingDto obj_ProfessionalTax)
        {
            var professionalTax = _mapper.Map<TDSSlabsSetting>(obj_ProfessionalTax);
            var result = await _Tax_DL.CreateTDSSlabsSetting(professionalTax);
            ProfessionalTaxResponse professionalTaxResponse = new ProfessionalTaxResponse();
            if (result != null)
            {
                professionalTaxResponse.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                professionalTaxResponse.Errors = new List<string>();
            }
            return professionalTaxResponse;

        }

        public List<TDSSlabsSettingDto> TDSSlabsSettingList()
        {
            List<TDSSlabsSetting> ProfessionalTaxfromdb = _Tax_DL.TDSSlabsSettingList();
            List<TDSSlabsSettingDto> professionalTaxDtos = _mapper.Map<List<TDSSlabsSettingDto>>(ProfessionalTaxfromdb);
            return professionalTaxDtos;
        }

        public async Task<TDSSlabsSettingDto> TDSSlabsSettingListById(Guid TDSSlabsSettingID)
        {
            var ProfessionalTaxrequest = await _Tax_DL.TDSSlabsSettingListById(TDSSlabsSettingID);
            TDSSlabsSettingDto professionalTaxDto = _mapper.Map<TDSSlabsSettingDto>(ProfessionalTaxrequest);
            return professionalTaxDto;
        }

        public async Task<ProfessionalTaxResponse> TDSSlabsSettingUpdate(TDSSlabsSettingDto professionalTaxDto)
        {
            TDSSlabsSetting professionalTax = _mapper.Map<TDSSlabsSetting>(professionalTaxDto);

            var result = await _Tax_DL.TDSSlabsSettingUpdate(professionalTax);
            ProfessionalTaxResponse professionalTaxResponse = new ProfessionalTaxResponse();
            if (result != null)
            {
                professionalTaxResponse.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                professionalTaxResponse.Errors = new List<string>();
            }
            return professionalTaxResponse;
        }

        public async Task<List<EmployeeDetailTDSResponseDto>> GetEmployeeSalarySummaryAsync(Guid financialYearId)
        {
            return await _Tax_DL.GetEmployeeSalarySummaryAsync(financialYearId);
        }



        //public async Task<List<TDSCalculationResponseDto>> CalculateTDSAsync( List<EmployeeDetailTDSResponseDto> employees)
        //{
        //    var responseList = new List<TDSCalculationResponseDto>();

        //    // 1️⃣ Get Standard Deduction
        //    var (stdDeductionId, stdDeductionAmount) =
        //        await _Tax_DL.GetLatestStandardDeductionAsync();

        //    // 2️⃣ Get & sort slabs
        //    var slabs = await _Tax_DL.GetTDSSlabsAsync(stdDeductionId);
        //    var sortedSlabs = slabs.OrderBy(x => x.MinAmount ?? 0).ToList();

        //    foreach (var emp in employees)
        //    {
        //        // ===============================
        //        // 🔹 BASIC CALCULATION
        //        // ===============================
        //        decimal annualSalary = emp.AnnualSalary ?? 0;
        //        decimal taxableIncome = Math.Max(annualSalary - (stdDeductionAmount ?? 0), 0);

        //        decimal totalTax = 0;
        //        decimal income = taxableIncome;

        //        // ===============================
        //        // 🔹 SLAB-WISE TAX CALCULATION
        //        // ===============================
        //        foreach (var slab in sortedSlabs)
        //        {
        //            decimal min = slab.MinAmount ?? 0;
        //            decimal max = (slab.MaxAmount == null || slab.MaxAmount == 0)
        //                ? decimal.MaxValue
        //                : slab.MaxAmount.Value;

        //            if (income <= min) continue;

        //            decimal taxableAmount = Math.Min(income, max) - min;
        //            if (taxableAmount <= 0) continue;

        //            decimal rawRate = slab.Rate ?? 0;
        //            decimal rate = rawRate > 1 ? rawRate / 100 : rawRate;

        //            totalTax += taxableAmount * rate;
        //        }

        //        totalTax = Math.Round(totalTax, 0);

        //        // ===============================
        //        // 🔹 CHECK EXISTING TDS HEADER
        //        // ===============================
        //        var existingHeader =
        //            await _Tax_DL.GetEmployeeTDSHeaderAsync(emp.EmployeeId, emp.FinancialYearID);

        //        // =====================================================
        //        // 🟢 CASE 1: NO OLD RECORD (OLD LOGIC – SAME AS BEFORE)
        //        // =====================================================
        //        if (existingHeader == null)
        //        {
        //            int currentMonth = DateTime.Now.Month;
        //            int remainingMonths = (currentMonth >= 4)
        //                ? (16 - currentMonth)
        //                : (4 - currentMonth + 12);






        //            if (remainingMonths <= 0) remainingMonths = 12;

        //            decimal monthlyTax = remainingMonths > 0
        //                ? totalTax / remainingMonths
        //                : 0;

        //            DateTime startMonth =
        //                new DateTime(DateTime.Now.Year, currentMonth, 1);

        //            var schedules = new List<TDSCalculationScheduleDto>();

        //            for (int i = 0; i < remainingMonths; i++)
        //            {
        //                schedules.Add(new TDSCalculationScheduleDto
        //                {
        //                    MonthAndYear = startMonth.AddMonths(i),
        //                    MonthlyIncome = emp.MonthlySalary ?? 0,
        //                    TaxDeduction = Math.Round(monthlyTax, 2),
        //                    TDSStatus = "Pending",
        //                    Revised = "No"
        //                });
        //            }

        //            responseList.Add(new TDSCalculationResponseDto
        //            {
        //                EmployeeId = emp.EmployeeId,
        //                EmployeeCode = emp.EmployeeCode,
        //                Name = emp.Name,
        //                MonthlySalary = emp.MonthlySalary,
        //                AnnualSalary = emp.AnnualSalary,
        //                TaxableIncome = taxableIncome,
        //                AnnualTax = totalTax,
        //                MonthlyTax = Math.Round(monthlyTax, 0),
        //                TDSSchedules = schedules
        //            });

        //            continue;
        //        }

        //        // =====================================================
        //        // 🔁 CASE 2: OLD RECORD EXISTS (REVISION LOGIC)
        //        // =====================================================

        //        // 🔹 Old values
        //        //decimal oldTotalTax = existingHeader.TotalTax ?? 0;
        //        //decimal oldBalanceTax = existingHeader.BalanceTaxAmount ?? 0;
        //        decimal oldTotalTax = existingHeader.TotalTax < 0
        //                     ? 0
        //                     : existingHeader.TotalTax;

        //        decimal oldBalanceTax = existingHeader.BalanceTaxAmount < 0
        //            ? 0
        //            : existingHeader.BalanceTaxAmount;

        //        // 🔹 Paid Tax = Total - Balance
        //        decimal paidTax = oldTotalTax - oldBalanceTax;
        //        if (paidTax < 0) paidTax = 0;

        //        // 🔹 Adjust new tax (avoid double deduction)
        //        decimal revisedTotalTax = totalTax - paidTax;
        //        if (revisedTotalTax < 0) revisedTotalTax = 0;

        //        // 🔹 Get old schedules
        //        var oldSchedules =
        //            await _Tax_DL.GetEmployeeTDSSchedulesAsync(
        //                existingHeader.EmployeeTDSHeaderID);

        //        // 🔹 Paid schedules (unchanged)
        //        var paidSchedules = oldSchedules
        //            .Where(x => x.TDSStatus == "Paid")
        //            .Select(x => new TDSCalculationScheduleDto
        //            {
        //                MonthAndYear = x.MonthAndYear,
        //                MonthlyIncome = x.MonthlyIncome,
        //                TaxDeduction = (decimal)x.TaxDeduction,
        //                TDSStatus = "Paid",
        //                Revised = "No"
        //            }).ToList();

        //        // 🔹 Pending schedules
        //        var pendingSchedules = oldSchedules
        //            .Where(x => x.TDSStatus != "Paid")
        //            .OrderBy(x => x.MonthAndYear)
        //            .ToList();

        //        int pendingMonths = pendingSchedules.Count;

        //        decimal revisedMonthlyTax = pendingMonths > 0
        //            ? revisedTotalTax / pendingMonths
        //            : 0;

        //        var revisedPendingSchedules = pendingSchedules
        //            .Select(x => new TDSCalculationScheduleDto
        //            {
        //                MonthAndYear = x.MonthAndYear,
        //                MonthlyIncome = x.MonthlyIncome,
        //                TaxDeduction = Math.Round(revisedMonthlyTax, 2),
        //                TDSStatus = "Pending",
        //                Revised = "Yes"
        //            }).ToList();

        //        // 🔹 Combine schedules
        //        var finalSchedules = new List<TDSCalculationScheduleDto>();
        //        finalSchedules.AddRange(paidSchedules);
        //        finalSchedules.AddRange(revisedPendingSchedules);

        //        // 🔹 Final response
        //        responseList.Add(new TDSCalculationResponseDto
        //        {
        //            EmployeeId = emp.EmployeeId,
        //            EmployeeCode = emp.EmployeeCode,
        //            Name = emp.Name,
        //            MonthlySalary = emp.MonthlySalary,
        //            AnnualSalary = emp.AnnualSalary,
        //            TaxableIncome = taxableIncome,
        //            AnnualTax = revisedTotalTax,
        //            MonthlyTax = Math.Round(revisedMonthlyTax, 0),
        //            TDSSchedules = finalSchedules
        //        });
        //    }

        //    return responseList;
        //}




        public async Task<List<TDSCalculationResponseDto>> CalculateTDSAsync(List<EmployeeDetailTDSResponseDto> employees)
        {
            var responseList = new List<TDSCalculationResponseDto>();

            // 1️⃣ Get Standard Deduction
            var (stdDeductionId, stdDeductionAmount) =
                await _Tax_DL.GetLatestStandardDeductionAsync();

            // 2️⃣ Get & sort slabs
            var slabs = await _Tax_DL.GetTDSSlabsAsync(stdDeductionId);
            var sortedSlabs = slabs.OrderBy(x => x.MinAmount ?? 0).ToList();

            foreach (var emp in employees)
            {
                // ===============================
                // 🔹 BASIC CALCULATION
                // ===============================
                decimal annualSalary = emp.AnnualSalary ?? 0;
                decimal taxableIncome = Math.Max(annualSalary - (stdDeductionAmount ?? 0), 0);

                decimal totalTax = 0;
                decimal income = taxableIncome;

                // ===============================
                // 🔹 SLAB-WISE TAX CALCULATION
                // ===============================
                foreach (var slab in sortedSlabs)
                {
                    decimal min = slab.MinAmount ?? 0;
                    decimal max = (slab.MaxAmount == null || slab.MaxAmount == 0)
                        ? decimal.MaxValue
                        : slab.MaxAmount.Value;

                    if (income <= min) continue;

                    decimal taxableAmount = Math.Min(income, max) - min;
                    if (taxableAmount <= 0) continue;

                    decimal rawRate = slab.Rate ?? 0;
                    decimal rate = rawRate > 1 ? rawRate / 100 : rawRate;

                    totalTax += taxableAmount * rate;
                }

                totalTax = Math.Round(totalTax, 0);

                // ===============================
                // 🔹 CHECK EXISTING TDS HEADER
                // ===============================
                var existingHeader =
                    await _Tax_DL.GetEmployeeTDSHeaderAsync(emp.EmployeeId, emp.FinancialYearID);

                // =====================================================
                // 🟢 CASE 1: NO OLD RECORD (UPDATED FY LOGIC)
                // =====================================================
             
                if (existingHeader == null)
                {
                    // 🔹 Get all freeze records (existing method)
                    var freezeList = _Salary_DL.SalaryFreezingList();

                                  var freezeRecord = freezeList
                   .Where(x =>
                       x.FeozenStatus &&
                       x.SalaryMonthAndYear.HasValue &&
                       (
                           emp.CompanyBranchId == null ||
                           x.CompanyBranchId == emp.CompanyBranchId
                       )
                   )
                   .OrderByDescending(x => x.SalaryMonthAndYear)
                   .FirstOrDefault();
                 


                    DateTime startMonth;

                    if (freezeRecord != null && freezeRecord.SalaryMonthAndYear.HasValue)
                    {
                        // Start from next month after freeze
                        startMonth = freezeRecord.SalaryMonthAndYear.Value.AddMonths(1);
                    }
                    else
                    {
                        var today = DateTime.Now;
                        startMonth = new DateTime(today.Year, today.Month, 1);
                    }

                    // 🔹 Financial Year End (March)
                    DateTime fyEnd;

                    if (startMonth.Month >= 4)
                        fyEnd = new DateTime(startMonth.Year + 1, 3, 31);
                    else
                        fyEnd = new DateTime(startMonth.Year, 3, 31);

                    // 🔹 Calculate remaining months
                    int remainingMonths =
                        ((fyEnd.Year - startMonth.Year) * 12) +
                        fyEnd.Month - startMonth.Month + 1;

                    if (remainingMonths < 0)
                        remainingMonths = 0;

                    decimal monthlyTax = remainingMonths > 0
                        ? totalTax / remainingMonths
                        : 0;

                    var schedules = new List<TDSCalculationScheduleDto>();

                    for (int i = 0; i < remainingMonths; i++)
                    {
                        DateTime scheduleMonth = startMonth.AddMonths(i);

                        if (scheduleMonth > fyEnd)
                            break;

                        schedules.Add(new TDSCalculationScheduleDto
                        {
                            MonthAndYear = scheduleMonth,
                            MonthlyIncome = emp.MonthlySalary ?? 0,
                            TaxDeduction = Math.Round(monthlyTax, 2),
                            TDSStatus = "Pending",
                            Revised = "No"
                        });
                    }

                    responseList.Add(new TDSCalculationResponseDto
                    {
                        EmployeeId = emp.EmployeeId,
                        EmployeeCode = emp.EmployeeCode,
                        Name = emp.Name,
                        MonthlySalary = emp.MonthlySalary,
                        AnnualSalary = emp.AnnualSalary,
                        TaxableIncome = taxableIncome,
                        AnnualTax = totalTax,
                        MonthlyTax = Math.Round(monthlyTax, 0),
                        TDSSchedules = schedules
                    });

                    continue;
                }





                // =====================================================
                // 🔁 CASE 2: OLD RECORD EXISTS (REVISION LOGIC)
                // =====================================================

                // 🔹 Old values
                //decimal oldTotalTax = existingHeader.TotalTax ?? 0;
                //decimal oldBalanceTax = existingHeader.BalanceTaxAmount ?? 0;
                decimal oldTotalTax = existingHeader.TotalTax < 0
                             ? 0
                             : existingHeader.TotalTax;

                decimal oldBalanceTax = existingHeader.BalanceTaxAmount < 0
                    ? 0
                    : existingHeader.BalanceTaxAmount;

                // 🔹 Paid Tax = Total - Balance
                decimal paidTax = oldTotalTax - oldBalanceTax;
                if (paidTax < 0) paidTax = 0;

                // 🔹 Adjust new tax (avoid double deduction)
                decimal revisedTotalTax = totalTax - paidTax;
                if (revisedTotalTax < 0) revisedTotalTax = 0;

                // 🔹 Get old schedules
                var oldSchedules =
                    await _Tax_DL.GetEmployeeTDSSchedulesAsync(
                        existingHeader.EmployeeTDSHeaderID);

                // 🔹 Paid schedules (unchanged)
                var paidSchedules = oldSchedules
                    .Where(x => x.TDSStatus == "Paid")
                    .Select(x => new TDSCalculationScheduleDto
                    {
                        MonthAndYear = x.MonthAndYear,
                        MonthlyIncome = x.MonthlyIncome,
                        TaxDeduction = (decimal)x.TaxDeduction,
                        TDSStatus = "Paid",
                        Revised = "No"
                    }).ToList();

                // 🔹 Pending schedules
                var pendingSchedules = oldSchedules
                    .Where(x => x.TDSStatus != "Paid")
                    .OrderBy(x => x.MonthAndYear)
                    .ToList();

                int pendingMonths = pendingSchedules.Count;

                decimal revisedMonthlyTax = pendingMonths > 0
                    ? revisedTotalTax / pendingMonths
                    : 0;

                var revisedPendingSchedules = pendingSchedules
                    .Select(x => new TDSCalculationScheduleDto
                    {
                        MonthAndYear = x.MonthAndYear,
                        MonthlyIncome = x.MonthlyIncome,
                        TaxDeduction = Math.Round(revisedMonthlyTax, 2),
                        TDSStatus = "Pending",
                        Revised = "Yes"
                    }).ToList();

                // 🔹 Combine schedules
                var finalSchedules = new List<TDSCalculationScheduleDto>();
                finalSchedules.AddRange(paidSchedules);
                finalSchedules.AddRange(revisedPendingSchedules);

                // 🔹 Final response
                responseList.Add(new TDSCalculationResponseDto
                {
                    EmployeeId = emp.EmployeeId,
                    EmployeeCode = emp.EmployeeCode,
                    Name = emp.Name,
                    MonthlySalary = emp.MonthlySalary,
                    AnnualSalary = emp.AnnualSalary,
                    TaxableIncome = taxableIncome,
                    AnnualTax = revisedTotalTax,
                    MonthlyTax = Math.Round(revisedMonthlyTax, 0),
                    TDSSchedules = finalSchedules
                });
            }

            return responseList;
        }




























        public async Task<(bool IsSaved, string Message)> SaveBulkTDSAsync(
    List<EmployeeTDSHeaderDto> headers)
        {
            try
            {
                foreach (var dto in headers)
                {
                    // 🔹 Check existing header (Employee + FY)
                    var existingHeader =
                        await _Tax_DL.GetEmployeeTDSHeaderAsync(
                            dto.EmployeeID, dto.UtilityFinancialYearId);

                    EmployeeTDSHeader header;

                    // ==========================================
                    // 🟢 CASE 1: HEADER EXISTS → UPDATE
                    // ==========================================
                    if (existingHeader != null)
                    {
                        header = existingHeader;

                        header.FromDate = dto.FromDate;
                        header.ToDate = dto.ToDate;
                        header.MonthlySalary = dto.MonthlySalary;
                        header.AnnualSalary = dto.AnnualSalary;
                        header.ActualAnnualEarning = dto.ActualAnnualEarning;
                        header.TaxableIncome = dto.TaxableIncome;
                        header.TotalTax = dto.TotalTax;
                        header.MonthlyTax = dto.MonthlyTax;
                        header.BalanceTaxAmount = dto.BalanceTaxAmount;
                        header.ModifiedDate = DateTime.Now;

                        // 🔹 Remove ONLY pending schedules
                        var pendingSchedules =
                            await _Tax_DL.GetPendingSchedulesAsync(
                                header.EmployeeTDSHeaderID);

                        if (pendingSchedules.Any())
                            _Tax_DL.RemoveSchedules(pendingSchedules);
                    }
                    // ==========================================
                    // 🟢 CASE 2: HEADER DOES NOT EXIST → INSERT
                    // ==========================================
                    else
                    {
                        header = new EmployeeTDSHeader
                        {
                            EmployeeTDSHeaderID = Guid.NewGuid(),
                            EmployeeID = dto.EmployeeID,
                            FromDate = dto.FromDate,
                            ToDate = dto.ToDate,
                            MonthlySalary = dto.MonthlySalary,
                            AnnualSalary = dto.AnnualSalary,
                            ActualAnnualEarning = dto.ActualAnnualEarning,
                            TaxableIncome = dto.TaxableIncome,
                            TotalTax = dto.TotalTax,
                            MonthlyTax = dto.MonthlyTax,
                            BalanceTaxAmount = dto.BalanceTaxAmount,
                            Status = dto.Status,
                            UtilityFinancialYearId = dto.UtilityFinancialYearId,
                            CreatedDate = DateTime.Now
                        };

                        await _Tax_DL.AddHeaderAsync(header);
                    }

                    // ==========================================
                    // 🔹 INSERT ONLY NEW PENDING SCHEDULES
                    // ==========================================
                    foreach (var sch in dto.Schedules.Where(x => x.TDSStatus != "Paid"))
                    {
                        var schedule = new EmployeeTDSSchedule
                        {
                            EmployeeTDSScheduleID = Guid.NewGuid(),
                            EmployeeTDSHeaderID = header.EmployeeTDSHeaderID,
                            MonthAndYear = sch.MonthAndYear,
                            MonthlyIncome = sch.MonthlyIncome,
                            TaxDeduction = sch.TaxDeduction,
                            TDSStatus = sch.TDSStatus,
                            Revised = sch.Revised,
                            CreatedDate = DateTime.Now
                        };

                        await _Tax_DL.AddScheduleAsync(schedule);
                    }

                    // ==========================================
                    // 🔹 UPDATE EMPLOYEE CTC (TDS PAYHEAD)
                    // ==========================================
                    var activeCtc =
                        await _Tax_DL.GetActiveEmployeeCtcAsync(dto.EmployeeID);

                    if (activeCtc != null)
                    {
                        var tdsDetail =
                            await _Tax_DL.GetTdsCtcDetailAsync(
                                activeCtc.EmployeeCtcId);

                        if (tdsDetail != null)
                        {
                            tdsDetail.Value = dto.MonthlyTax;
                            tdsDetail.ModifiedDate = DateTime.Now;
                            _Tax_DL.UpdateEmployeeCtcDetail(tdsDetail);
                        }
                    }
                }

                await _Tax_DL.SaveChangesAsync();
                return (true, "TDS saved/updated successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"Error while saving TDS: {ex.Message}");
            }
        }



        public async Task<List<EmployeeTDSHeaderDto>> GetTDSByEmployeeAsync(Guid employeeId)
        {
            var headers = await _Tax_DL.GetHeadersByEmployeeAsync(employeeId);

            return headers.Select(h => new EmployeeTDSHeaderDto
            {
                EmployeeTDSHeaderID = h.EmployeeTDSHeaderID,
                EmployeeID = h.EmployeeID,
                EmployeeName = string.Join(" ",
            h.EmployeeBasicDetails.EmployeeFirstName,
            h.EmployeeBasicDetails.EmployeeLastName
        ).Trim(),

                EmployeeCode = h.EmployeeBasicDetails.EmployeeCode,

                DepartmentName = h.EmployeeBasicDetails.Department != null
            ? h.EmployeeBasicDetails.Department.DepartmentName
            : string.Empty,

                // ✅ PAN FROM STATUTORY TABLE
               


                FromDate = h.FromDate,
                ToDate = h.ToDate,
                MonthlySalary = h.MonthlySalary,
                AnnualSalary = h.AnnualSalary,
                ActualAnnualEarning = h.ActualAnnualEarning,
                TaxableIncome = h.TaxableIncome,
                TotalTax = h.TotalTax,
                MonthlyTax = h.MonthlyTax,
                Status = h.Status,
                UtilityFinancialYearId = h.UtilityFinancialYearId,
                Schedules = h.EmployeeTDSSchedules.Select(s => new EmployeeTDSScheduleDto
                {
                    EmployeeTDSScheduleID = s.EmployeeTDSScheduleID,
                    EmployeeTDSHeaderID = s.EmployeeTDSHeaderID,
                    MonthAndYear = s.MonthAndYear,
                    MonthlyIncome = s.MonthlyIncome,
                    TaxDeduction = s.TaxDeduction,
                    TDSStatus = s.TDSStatus,
                    Revised = s.Revised
                }).ToList()
            }).ToList();
        }

        public async Task<List<EmployeeTDSHeaderDto>> GetTDSByFinancialYearAsync(Guid financialYearId)
        {
            var headers = await _Tax_DL.GetHeadersByFinancialYearAsync(financialYearId);

            return headers.Select(h => new EmployeeTDSHeaderDto
            {
                EmployeeTDSHeaderID = h.EmployeeTDSHeaderID,
                EmployeeID = h.EmployeeID,
                EmployeeName = string.Join(" ",
            h.EmployeeBasicDetails.EmployeeFirstName,
            h.EmployeeBasicDetails.EmployeeLastName
        ).Trim(),

                EmployeeCode = h.EmployeeBasicDetails.EmployeeCode,

                FromDate = h.FromDate,
                ToDate = h.ToDate,
                MonthlySalary = h.MonthlySalary,
                AnnualSalary = h.AnnualSalary,
                ActualAnnualEarning = h.ActualAnnualEarning,
                TaxableIncome = h.TaxableIncome,
                TotalTax = h.TotalTax,
                MonthlyTax = h.MonthlyTax,
                Status = h.Status,
                UtilityFinancialYearId = h.UtilityFinancialYearId,
                Schedules = h.EmployeeTDSSchedules.Select(s => new EmployeeTDSScheduleDto
                {
                    EmployeeTDSScheduleID = s.EmployeeTDSScheduleID,
                    EmployeeTDSHeaderID = s.EmployeeTDSHeaderID,
                    MonthAndYear = s.MonthAndYear,
                    MonthlyIncome = s.MonthlyIncome,
                    TaxDeduction = s.TaxDeduction,
                    TDSStatus = s.TDSStatus,
                    Revised = s.Revised
                }).ToList()
            }).ToList();
        }



        //public async Task<List<EmployeeCtcWithTDSResponseDto>> GetEmployeeCtcByEmployeeIdAsync(Guid employeeId)
        //{
        //    var data = await _Tax_DL.GetEmployeeCtcByEmployeeIdAsync(employeeId);

        //    return data.Select(x => new EmployeeCtcWithTDSResponseDto
        //    {
        //        EmployeeCtcId = x.EmployeeCtcId,
        //        EmployeeId = x.EmployeeId,
        //        EmployeeName = x.EmployeeBasicDetail.EmployeeFirstName,
        //        EmployeeCode = x.EmployeeBasicDetail.EmployeeCode,
        //        EffectiveDate = x.EffectiveDate,
        //        CtcAmount = x.CtcAmount,
        //        MonthlyCtcAmount = x.MonthlyCtcAmount
        //    }).ToList();
        //}

        public async Task<List<EmployeeCtcWithTDSResponseDto>> GetEmployeeCtcByEmployeeIdAsync(Guid employeeId)
        {
            var data = await _Tax_DL.GetEmployeeCtcByEmployeeIdAsync(employeeId);

            // Ensure ascending order (important safety check)
            var orderedData = data
                .OrderBy(x => x.EffectiveDate)
                .ToList();

            var response = new List<EmployeeCtcWithTDSResponseDto>();

            for (int i = 0; i < orderedData.Count; i++)
            {
                var current = orderedData[i];
                decimal? previousCtc = 0;
                decimal? incrementPercentage = 0;

                if (i > 0)
                {
                    previousCtc = orderedData[i - 1].CtcAmount;

                    if (previousCtc > 0)
                    {
                        incrementPercentage =
                            ((current.CtcAmount - previousCtc) / previousCtc) * 100;
                    }
                }

                response.Add(new EmployeeCtcWithTDSResponseDto
                {
                    EmployeeCtcId = current.EmployeeCtcId,
                    EmployeeId = current.EmployeeId,
                    EmployeeName = current.EmployeeBasicDetail.EmployeeFirstName,
                    EmployeeCode = current.EmployeeBasicDetail.EmployeeCode,
                    EffectiveDate = current.EffectiveDate,
                    CtcAmount = current.CtcAmount,
                    MonthlyCtcAmount = current.MonthlyCtcAmount,
                    PreviousCtcAmount = previousCtc,
                    IncrementPercentage = Math.Round((decimal)incrementPercentage, 2)
                });
            }

            return response;
        }

        public async Task<List<object>> GetDistinctFinancialYearsAsync()
        {
            return await _Tax_DL.GetDistinctFinancialYearsFromTDSAsync();
        }




        //........................................x.............................................x......................................x........................................x........................x

        public async Task<ProfessionalTaxResponse> CreateProfessionalTax(ProfessionalTaxDto obj_ProfessionalTax)
        {
            var professionalTax = _mapper.Map<ProfessionalTax>(obj_ProfessionalTax);
            var result = await _Tax_DL.CreateProfessionalTax(professionalTax);
            ProfessionalTaxResponse professionalTaxResponse = new ProfessionalTaxResponse();
            if (result != null)
            {
                professionalTaxResponse.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                professionalTaxResponse.Errors = new List<string>();
            }
            return professionalTaxResponse;

        }

        public List<ProfessionalTaxDto> ProfessionalTaxList()
        {
            List<ProfessionalTax> ProfessionalTaxfromdb = _Tax_DL.ProfessionalTaxList();
            List<ProfessionalTaxDto> professionalTaxDtos = _mapper.Map<List<ProfessionalTaxDto>>(ProfessionalTaxfromdb);
            return professionalTaxDtos;
        }

        public async Task<ProfessionalTaxDto> ProfessionalTaxById(Guid guidprofessionalTaxId)
        {
            var ProfessionalTaxrequest = await _Tax_DL.ProfessionalTaxById(guidprofessionalTaxId);
            ProfessionalTaxDto professionalTaxDto = _mapper.Map<ProfessionalTaxDto>(ProfessionalTaxrequest);
            return professionalTaxDto;
        }

        public async Task<ProfessionalTaxResponse> ProfessionalTaxUpdate(ProfessionalTaxDto professionalTaxDto)
        {
            ProfessionalTax professionalTax = _mapper.Map<ProfessionalTax>(professionalTaxDto);

            var result = await _Tax_DL.ProfessionalTaxUpdate(professionalTax);
            ProfessionalTaxResponse professionalTaxResponse = new ProfessionalTaxResponse();
            if (result != null)
            {
                professionalTaxResponse.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                professionalTaxResponse.Errors = new List<string>();
            }
            return professionalTaxResponse;
        }

        public async Task<bool> DeleteProfessionalTax(Guid guidprofessionalTaxId)
        {
            var professionalTaxToDelet = await _Tax_DL.DeleteProfessionalTax(guidprofessionalTaxId);
            return professionalTaxToDelet != null;

         
        }


        /////



        public async Task<ProfessionalTaxSlabResponse> CreateProfessionalTaxSlab(ProfessionalTaxSlabDto obj_ProfessionalTaxSlabDto)
        {
            var professionalTaxSlab = _mapper.Map<ProfessionalTaxSlab>(obj_ProfessionalTaxSlabDto);
            var result = await _Tax_DL.CreateProfessionalTaxSlab(professionalTaxSlab);
            ProfessionalTaxSlabResponse professionalTaxSlabResponse = new ProfessionalTaxSlabResponse();
            if (result != null)
            {
                professionalTaxSlabResponse.IsSuccessfulProfessionalTaxSlab = true;
            }
            else
            {
                professionalTaxSlabResponse.Errors = new List<string>();
            }
            return professionalTaxSlabResponse;

        }

        public List<ProfessionalTaxSlabDto> ProfessionalTaxSlabList()
        {
            List<ProfessionalTaxSlab> ProfessionalTaxSlabfromdb = _Tax_DL.ProfessionalTaxSlabList();
            List<ProfessionalTaxSlabDto> professionalTaxSlabDtos = _mapper.Map<List<ProfessionalTaxSlabDto>>(ProfessionalTaxSlabfromdb);
            return professionalTaxSlabDtos;
        }

        public async Task<ProfessionalTaxSlabDto> ProfessionalTaxSlabById(Guid guidprofessionalTaxSlabId)
        {
            var ProfessionalTaxSlabrequest = await _Tax_DL.ProfessionalTaxSlabById(guidprofessionalTaxSlabId);
            ProfessionalTaxSlabDto professionalTaxSlabDto = _mapper.Map<ProfessionalTaxSlabDto>(ProfessionalTaxSlabrequest);
            return professionalTaxSlabDto;
        }

        public async Task<ProfessionalTaxSlabResponse> ProfessionalTaxSlabUpdate(ProfessionalTaxSlabDto professionalTaxSlabDto)
        {
            ProfessionalTaxSlab professionalTaxSlab = _mapper.Map<ProfessionalTaxSlab>(professionalTaxSlabDto);

            var result = await _Tax_DL.ProfessionalTaxSlabUpdate(professionalTaxSlab);
            ProfessionalTaxSlabResponse professionalTaxSlabResponse = new ProfessionalTaxSlabResponse();
            if (result != null)
            {
                professionalTaxSlabResponse.IsSuccessfulProfessionalTaxSlab = true;
            }
            else
            {
                professionalTaxSlabResponse.Errors = new List<string>();
            }
            return professionalTaxSlabResponse;
        }

        public async Task<bool> DeleteProfessionalTaxSlab(Guid guidprofessionalTaxSlabId)
        {
            var professionalTaxSlabToDelet = await _Tax_DL.DeleteProfessionalTaxSlab(guidprofessionalTaxSlabId);
            return professionalTaxSlabToDelet != null;


        }

    }
}
