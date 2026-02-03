using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IAttendanceService_BL
    {
        Task<FaceVerifyResponse> CreateEmployeeAttendance(FaceVerifyRequest request);
        Task<List<FaceVerifyResponse>> CreateEmployeesAttendance(List<FaceVerifyRequest> requests);
        Task<FaceVerifyResponse> RegisterEmployeeFace(FaceEnrollRequest request);
        Task<FaceVerifyResponse> UpdateEmployeeFace(FaceEnrollRequest request);
    }
}
