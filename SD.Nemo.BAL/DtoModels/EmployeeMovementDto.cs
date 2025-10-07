namespace SD.Nemo.BAL.DtoModels
{
    public class EmployeeMovementDto
    {
        public Guid MovementID { get; set; }
        public Guid EmployeeAttendanceSouceId { get; set; }
        public Guid ShiftID { get; set; }
        public Guid branchOtSettingId { get; set; }

        public string MovementType { get; set; }
        public DateTime MovementTime { get; set; }

    }
}
