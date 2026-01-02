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

            var source = await _context.AttendenceSources
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Name == request.SourceName);

            if (source == null) return;

            var empSource = await _context.EmployeeAttendanceSources
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmployeeId == employee.EmployeeId && e.SourceID == source.SourceID);

            var latestShift = await _context.ShiftAllocations
                .AsNoTracking()
                .Where(s => s.EmployeeId == employee.EmployeeId)
                .OrderByDescending(s => s.EffectiveDate)
                .FirstOrDefaultAsync();

            var detail = new EmployeeFaceDetail
            {
                EmployeeId = employee.EmployeeId,
                EmployeeAttendanceSouceId = empSource?.EmployeeAttendanceSouceId,
                ShiftId = latestShift?.ShiftID,
                FaceDescriptor = JsonConvert.SerializeObject(request.FaceData)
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
                ShiftId = d.ShiftId,
                Descriptor = string.IsNullOrEmpty(d.FaceDescriptor) 
                    ? new List<float>() 
                    : JsonConvert.DeserializeObject<List<float>>(d.FaceDescriptor)
            }).ToList();
        }
    }
}
