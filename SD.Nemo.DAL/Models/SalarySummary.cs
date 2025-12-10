using SD_Nemo_API.Data;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SD.Nemo.DAL.Models
{
    public class SalarySummary : BaseClass
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("SalarySummaryId")]
        public Guid SalarySummaryId { get; set; }

        [Required]
        public string Month { get; set; }

        [Required]
        public string SalaryYear { get; set; }

        /// <summary>
        /// Total fixed salary amount (TotalSalary) of all employees processed for this month
        /// </summary>
        public decimal TotalFixedSalaryAmount { get; set; }

        /// <summary>
        /// Total gross salary amount (MonthlySalaryAmount) of all employees processed for this month
        /// </summary>
        public decimal TotalGrossSalary { get; set; }

        /// <summary>
        /// Total deductions (MonthlySalaryDeduction) of all employees processed for this month
        /// </summary>
        public decimal TotalDeductions { get; set; }

        /// <summary>
        /// Total net salary amount (MonthlySalaryNetAmount) of all employees processed for this month
        /// </summary>
        public decimal TotalNetSalary { get; set; }

        /// <summary>
        /// Total earned salary amount (MonthlySalaryAmount) of all employees processed for this month
        /// </summary>
        public decimal TotalEarnedSalaryAmount { get; set; }

        /// <summary>
        /// Total number of employees whose salary is processed for this month
        /// </summary>
        public int TotalEmployeesProcessed { get; set; }

        /// <summary>
        /// The last date on which the salary for this month was processed
        /// </summary>
        public DateTime PayRunDate { get; set; }
    }
}

