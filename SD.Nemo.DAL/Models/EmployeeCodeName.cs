using System;

namespace SD.Nemo.DAL.Models
{
    public class EmployeeCodeName
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
    }
}

