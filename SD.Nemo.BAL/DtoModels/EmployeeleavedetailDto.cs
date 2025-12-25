namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeleavedetailDto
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

        }

    public class EmployeeleavedetailResponseDto
    {

        public Guid EmployeeleaveDetailID { get; set; }
        public Guid EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeCode { get; set; }

        public Guid? LeaveYearId { get; set; }

        public Guid? LeaveTypeMasterId { get; set; }
        public string? LeaveTypeName { get; set; }

        public decimal? TotalEntitlement { get; set; }
        public decimal? TotalEcumulated { get; set; }
        public decimal? Availed { get; set; }
        public decimal? TotalAvailable { get; set; }
        public decimal? TotalApplied { get; set; }

    }

}

