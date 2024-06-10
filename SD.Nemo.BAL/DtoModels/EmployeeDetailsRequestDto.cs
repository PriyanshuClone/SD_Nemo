using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeDetailsRequestDto
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public Guid DesignationId { get; set; }
        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        public int Status { get; set; }
        public Guid CompanyId { get; set; }
        public Guid CompanyBranchId { get; set; }



        //Employee Attendance

        public Guid EmployeeAttendanceId { get; set; }
        public string? AttendanceMonth { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int Holidays { get; set; }
        public int WeekOffDays { get; set; }
        public int CompOffDays { get; set; }
        public int? LeavesAvailed { get; set; }
        public int ArrearDays { get; set; }
        public int TotalDaysPayable { get; set; }
        //public int Status { get; set; }

        // Employee Ctc

        public Guid EmployeeCtcId { get; set; }
        public Guid? PayHeadTemplateId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal? CtcAmount { get; set; }
        //public int Status { get; set; }


        // Employee Ctc Detail

        public Guid EmployeeCtcDetailId { get; set; }
        public Guid PayHeadId { get; set; }
        [ForeignKey(nameof(PayHeadId))]
        public PayHead PayHead { get; set; }
        public decimal Value { get; set; }
        //public int Status { get; set; }


        // Employee Bank Details

        public Guid EmployeeBankDetailId { get; set; }
        public string AccountNumber { get; set; }
        public string Ifsccode { get; set; } = null!;
        public string? MicrCode { get; set; }
        public string AccountHolderName { get; set; } = null!;
        public string BranchName { get; set; } = null!;
        public string? BranchAddress { get; set; }
        public string Bank { get; set; } = null!;
        public string AccountType { get; set; } = null!;
        //public string Status { get; set; } = null!;
        public string? PaymentType { get; set; }
        public string? CancelledCheque { get; set; }

        //EmployeeLoanPayment

        public Guid EmployeeLoanPaymentId { get; set; }

        public decimal LoanAmount { get; set; }
        public decimal InstallmentAmount { get; set; }

        public int LoanTenure { get; set; }
        //[Precision(18, 2)]
        public DateTime? DateofPayment { get; set; }
        public DateTime? EMIStartdate { get; set; }
        public DateTime? EMIEnddate { get; set; }
        public decimal? Balance { get; set; }

        public Guid LoanId { get; set; }
        //[Precision(18, 2)]
        [ForeignKey(nameof(LoanId))]
        public Loan Loan { get; set; }

        public int? Remarks { get; set; }

    }
}
