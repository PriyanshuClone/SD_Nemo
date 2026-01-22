using System;
using System.Collections.Generic;

namespace SD.Nemo.BAL.DtoModels
{
    /// <summary>
    /// DTO for Employee with Roles information
    /// </summary>
    public class EmployeeWithRolesDto
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? BranchName { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }
}
