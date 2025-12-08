using System;

namespace SD.Nemo.DAL.Models
{
    public class ShiftAllocationEmployeeStatusDto
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public Guid DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public Guid CompanyBranchId { get; set; }
        public Guid? ShiftAllocationId { get; set; }
        public Guid? ShiftId { get; set; }
        public string? ShiftName { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string AllocationStatus { get; set; } = string.Empty;
    }
}

