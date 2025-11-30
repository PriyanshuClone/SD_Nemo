using System;

namespace SD.Nemo.BAL.DtoModels
{
    /// <summary>
    /// DTO for today's latest check-in and check-out movement times
    /// </summary>
    public class TodayMovementDto
    {
        /// <summary>
        /// Employee ID
        /// </summary>
        public Guid EmployeeId { get; set; }

        /// <summary>
        /// Latest check-in time for today (null if no check-in found)
        /// </summary>
        public DateTime? LatestCheckInTime { get; set; }

        /// <summary>
        /// Latest check-out time for today (null if no check-out found)
        /// </summary>
        public DateTime? LatestCheckOutTime { get; set; }

        /// <summary>
        /// Movement ID for the latest check-in
        /// </summary>
        public Guid? CheckInMovementId { get; set; }

        /// <summary>
        /// Movement ID for the latest check-out
        /// </summary>
        public Guid? CheckOutMovementId { get; set; }
    }
}

