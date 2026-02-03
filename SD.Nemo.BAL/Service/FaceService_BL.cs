using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Data;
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
        private readonly SD_NemoDbContext _context;

        public FaceService_BL(IFaceRepository_DL faceRepository, SD_NemoDbContext context)
        {
            _faceRepository = faceRepository;
            _context = context;
        }

        public async Task SaveFaceAsync(SaveFaceRequestDto request)
        {
            var employee = await _context.EmployeeBasicDetails
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmployeeCode == request.EmployeeCode);

            if (employee == null) return;

            var sourceName = !string.IsNullOrEmpty(request.DeviceId) ? request.DeviceId : request.SourceName;

            var source = await _context.AttendenceSources
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Name == sourceName);

            if (source == null) return;

            var empSource = await _context.EmployeeAttendanceSources
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmployeeId == employee.EmployeeId && e.SourceID == source.SourceID);

            var detail = new EmployeeFaceDetail
            {
                EmployeeId = employee.EmployeeId,
                EmployeeAttendanceSouceId = empSource?.EmployeeAttendanceSouceId,
                FaceDescriptor = JsonConvert.SerializeObject(request.FaceData),
                CreatedBy = request.DeviceId ?? "System",
                CreatedDate = request.Timestamp ?? DateTime.UtcNow
            };

            await _faceRepository.SaveFaceAsync(detail);
        }

        public async Task<List<KioskDataResponseDto>> GetKioskDataAsync()
        {
            var details = await _faceRepository.GetKioskDataAsync();

            return details.Select(d => new KioskDataResponseDto
            {
                EmployeeId = d.EmployeeId,
                EmployeeName = $"{d.EmployeeBasicDetail?.EmployeeFirstName} {d.EmployeeBasicDetail?.EmployeeMiddleName} {d.EmployeeBasicDetail?.EmployeeLastName}".Replace("  ", " ").Trim(),
                EmployeeAttendanceSouceId = d.EmployeeAttendanceSouceId,
                // ShiftId = d.ShiftId, // Removed from model
                Descriptor = string.IsNullOrEmpty(d.FaceDescriptor) 
                    ? new List<float>() 
                    : JsonConvert.DeserializeObject<List<float>>(d.FaceDescriptor)
            }).ToList();
        }
        public async Task<(bool matched, Guid? employeeId, double confidence)> MatchFaceAsync(List<float> embedding)
        {
            const double SIMILARITY_THRESHOLD = 0.85;

            var storedFaces = await GetKioskDataAsync();
            
            double bestSimilarity = 0;
            Guid? bestMatchEmployeeId = null;

            foreach (var storedFace in storedFaces)
            {
                if (storedFace.Descriptor == null || !storedFace.Descriptor.Any()) continue;

                double similarity = CosineSimilarity(embedding, storedFace.Descriptor);

                if (similarity > bestSimilarity)
                {
                    bestSimilarity = similarity;
                    bestMatchEmployeeId = storedFace.EmployeeId;
                }
            }

            bool matched = bestSimilarity >= SIMILARITY_THRESHOLD;
            return (matched, bestMatchEmployeeId, bestSimilarity);
        }

        private double CosineSimilarity(List<float> v1, List<float> v2)
        {
            if (v1.Count != v2.Count) return 0;

            double dot = 0.0;
            double mag1 = 0.0;
            double mag2 = 0.0;

            for (int i = 0; i < v1.Count; i++)
            {
                dot += v1[i] * v2[i];
                mag1 += v1[i] * v1[i];
                mag2 += v2[i] * v2[i];
            }

            if (mag1 == 0 || mag2 == 0) return 0;

            return dot / (Math.Sqrt(mag1) * Math.Sqrt(mag2));
        }
    }
}
