using System;

namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeNameCodeDto
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
    }
}

