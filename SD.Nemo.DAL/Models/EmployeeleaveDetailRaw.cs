using System;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeleaveDetailRaw
    {
        public Guid EmployeeleaveDetailID { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid? LeaveYearId { get; set; }
        public Guid? LeaveTypeMasterId { get; set; }
        public decimal? TotalEntitlement { get; set; }
        public decimal? TotalEcumulated { get; set; }
        public decimal? Availed { get; set; }
        public decimal? TotalAvailable { get; set; }
        public decimal? TotalApplied { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        
        // Employee fields
        public string? EmployeeCode { get; set; }
        public string? EmployeeFirstName { get; set; }
        public string? EmployeeMiddleName { get; set; }
        public string? EmployeeLastName { get; set; }
        
        // Leave Type fields
        public string? LeaveTypeName { get; set; }
        
        // Leave Year fields
        public string? LeaveYearName { get; set; }
    }
}
