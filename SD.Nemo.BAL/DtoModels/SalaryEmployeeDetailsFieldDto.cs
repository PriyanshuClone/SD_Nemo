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
    public class SalaryEmployeeDetailsFieldDto
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public Guid DesignationId { get; set; }
        public Guid DepartmentId { get; set; }

        public string EmployeeFirstName { get; set; } = null!;
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }

        public Guid? MinimumWagesCategoryId { get; set; }

        public int Status { get; set; }
        public Guid CompanyId { get; set; }
        public Guid CompanyBranchId { get; set; }





        // Employee Ctc

        public ICollection<SalaryEmployeeCtcFieldDto> SalaryEmployeeCtcFieldDtos { get; set; }

        // Employee Bank Details

        public ICollection<SalaryEmployeeBankDetailDto> SalaryEmployeeBankDetailDtos { get; set; }


        //Employee Attendance

        public ICollection<EmployeeAttendanceDto> EmployeeAttendanceDtos { get; set; }

        //EmployeeLoanPayment
        
        public ICollection<SalaryLoanPaymentFieldDto> SalaryLoanPaymentFieldDtos { get; set; }

        //pfdetailss
        public ICollection<EmployeePfDetail> EmployeePfDetails { get; set; }


    }
}
