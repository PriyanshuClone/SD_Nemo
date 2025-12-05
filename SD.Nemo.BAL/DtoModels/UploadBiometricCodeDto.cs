using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class UploadBiometricCodeDto
    {
        public Guid EmployeeId { get; set; }
        public Guid SourceID { get; set; }
        public int? BiometricCode { get; set; }
    }

    public class BulkUploadBiometricCodeRequestDto
    {
        public List<UploadBiometricCodeDto> BiometricCodes { get; set; } = new List<UploadBiometricCodeDto>();
    }

    public class BulkUploadBiometricCodeResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int TotalRecords { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<BiometricCodeUploadResult> Results { get; set; } = new List<BiometricCodeUploadResult>();
    }

    public class BiometricCodeUploadResult
    {
        public Guid EmployeeId { get; set; }
        public Guid SourceID { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}

