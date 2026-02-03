using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class AttendanceService_BL : IAttendanceService_BL
    {
        private readonly IFaceService_BL _faceService;
        private readonly IAttendanceRepository _attendanceRepository;

        public AttendanceService_BL(
            IFaceService_BL faceService, 
            IAttendanceRepository attendanceRepository)
        {
            _faceService = faceService;
            _attendanceRepository = attendanceRepository;
        }

        public async Task<FaceVerifyResponse> CreateEmployeeAttendance(FaceVerifyRequest request)
        {
            // 1. Face Matching
            var (matched, employeeId, confidence) = await _faceService.MatchFaceAsync(request.Embedding);

            if (!matched || !employeeId.HasValue)
            {
                return new FaceVerifyResponse
                {
                    Success = false,
                    Message = "Face not recognized.",
                    ServerTimestamp = DateTime.UtcNow
                };
            }

            // 2. Validate against request EmployeeId if provided
            if (request.EmployeeId.HasValue && request.EmployeeId.Value != employeeId.Value)
            {
                return new FaceVerifyResponse
                {
                    Success = false,
                    Message = "Face does not match the provided Employee ID.",
                    EmployeeId = employeeId,
                    ServerTimestamp = DateTime.UtcNow
                };
            }

            // 3. Duplicate Check (1-minute window)
            bool isDuplicate = await _attendanceRepository.IsDuplicatePunchAsync(employeeId.Value, request.AttendanceType, request.Timestamp);
            if (isDuplicate)
            {
                return new FaceVerifyResponse
                {
                    Success = false,
                    Message = "Duplicate punch detected.",
                    EmployeeId = employeeId,
                    ServerTimestamp = DateTime.UtcNow
                };
            }

            // 4. Get Employee Details for response
            var employee = await _attendanceRepository.GetEmployeeDetailsAsync(employeeId.Value);

            // 5. Get EmployeeAttendanceSource ID
            // We use "Mobile" as the source name for app-based face recognition
            var empSourceId = await _attendanceRepository.GetEmployeeAttendanceSourceIdAsync(employeeId.Value, "Mobile");

            if (!empSourceId.HasValue)
            {
                return new FaceVerifyResponse
                {
                    Success = false,
                    Message = "Attendance source 'Mobile' not configured in system.",
                    EmployeeId = employeeId,
                    ServerTimestamp = DateTime.UtcNow
                };
            }

            // 6. Mark Attendance (Save Movement)
            var movement = new EmployeeMovement
            {
                MovementID = Guid.NewGuid(),
                EmployeeAttendanceSouceId = empSourceId.Value,
                MovementType = request.AttendanceType,
                MovementTime = request.Timestamp,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                DeviceId = request.DeviceId,
                MatchConfidence = (decimal)confidence,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "FaceRecognitionAPI"
            };
            
            bool saved = await _attendanceRepository.SaveMovementAsync(movement);

            return new FaceVerifyResponse
            {
                Success = saved,
                Message = saved ? "Attendance marked successfully." : "Failed to save attendance.",
                EmployeeId = employeeId,
                EmployeeName = employee != null ? $"{employee.EmployeeFirstName} {employee.EmployeeLastName}" : "Unknown",
                MatchConfidence = confidence,
                ServerTimestamp = DateTime.UtcNow
            };
        }

        public async Task<List<FaceVerifyResponse>> CreateEmployeesAttendance(List<FaceVerifyRequest> requests)
        {
            var results = new List<FaceVerifyResponse>();
            foreach (var request in requests)
            {
                results.Add(await CreateEmployeeAttendance(request));
            }
            return results;
        }

        public async Task<FaceVerifyResponse> RegisterEmployeeFace(FaceEnrollRequest request)
        {
            var employee = await _attendanceRepository.GetEmployeeDetailsAsync(request.EmployeeId);
            if (employee == null)
            {
                return new FaceVerifyResponse { Success = false, Message = "Employee not found." };
            }

            var saveRequest = new SaveFaceRequestDto
            {
                EmployeeCode = employee.EmployeeCode,
                FaceData = request.Embedding,
                SourceName = "Mobile",
                DeviceId = request.DeviceId,
                Timestamp = request.Timestamp
            };

            await _faceService.SaveFaceAsync(saveRequest);

            return new FaceVerifyResponse
            {
                Success = true,
                Message = "Face registered successfully.",
                EmployeeId = request.EmployeeId,
                EmployeeName = $"{employee.EmployeeFirstName} {employee.EmployeeLastName}",
                ServerTimestamp = DateTime.UtcNow
            };
        }

        public async Task<FaceVerifyResponse> UpdateEmployeeFace(FaceEnrollRequest request)
        {
            // For now, update logic is the same as save in the underlying repository
            return await RegisterEmployeeFace(request);
        }
    }
}
