using SD.Nemo.BAL.DtoModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IFaceService_BL
    {
        Task SaveFaceAsync(SaveFaceRequestDto request);
        Task<List<KioskDataResponseDto>> GetKioskDataAsync();
        Task<(bool matched, Guid? employeeId, double confidence)> MatchFaceAsync(List<float> embedding);
    }
}
