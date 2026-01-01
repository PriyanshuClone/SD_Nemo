using Newtonsoft.Json;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class FaceService_BL : IFaceService_BL
    {
        private readonly IFaceRepository_DL _faceRepository;

        public FaceService_BL(IFaceRepository_DL faceRepository)
        {
            _faceRepository = faceRepository;
        }

        public async Task SaveFaceAsync(SaveFaceRequestDto request)
        {
            var detail = new EmployeeFaceDetail
            {
                EmployeeId = request.EmployeeId,
                EmployeeAttendanceSouceId = request.EmployeeAttendanceSouceId,
                FaceDescriptor = JsonConvert.SerializeObject(request.FaceDescriptor)
            };

            await _faceRepository.SaveFaceAsync(detail);
        }

        public async Task<List<KioskDataResponseDto>> GetKioskDataAsync()
        {
            var details = await _faceRepository.GetKioskDataAsync();

            return details.Select(d => new KioskDataResponseDto
            {
                EmployeeId = d.EmployeeId,
                EmployeeAttendanceSouceId = d.EmployeeAttendanceSouceId,
                Descriptor = string.IsNullOrEmpty(d.FaceDescriptor) 
                    ? new List<float>() 
                    : JsonConvert.DeserializeObject<List<float>>(d.FaceDescriptor)
            }).ToList();
        }
    }
}
