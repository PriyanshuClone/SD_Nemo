namespace SD.Nemo.BAL.DtoModels
{
    public class AttendanceRegularizationRequestsDto
    {
        public Guid RegularizationRequestId { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid RegularizationTypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string RequestStatus { get; set; } = "Pending";
        public DateTime DateOfRegularization { get; set; }
        public string CheckType { get; set; }
        public string Time { get; set; }
        public string ReasonForRegularization { get; set; }
    }
}
