using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SD.Nemo.BAL.DtoModels
{
    public class FaceVerifyRequest
    {
        public Guid? EmployeeId { get; set; }

        [Required]
        public List<float> Embedding { get; set; }

        [Range(-90, 90)]
        public decimal Latitude { get; set; }

        [Range(-180, 180)]
        public decimal Longitude { get; set; }

        [Required]
        [MaxLength(100)]
        public string DeviceId { get; set; }

        [Required]
        [RegularExpression("^(IN|OUT)$")]
        public string AttendanceType { get; set; }

        [Required]
        public DateTime Timestamp { get; set; }
    }

    public class FaceVerifyResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Guid? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public double MatchConfidence { get; set; }
        public DateTime ServerTimestamp { get; set; }
    }

    public class FaceEnrollRequest
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        public List<float> Embedding { get; set; }

        public string DeviceId { get; set; }

        public DateTime? Timestamp { get; set; }
    }
}
