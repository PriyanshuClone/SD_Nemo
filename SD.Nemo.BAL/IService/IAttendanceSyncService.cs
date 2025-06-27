using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IAttendanceSyncService
    {
        Task<bool> SyncMonthlyAttendanceAsync();

        Task<List<CosecAttendanceDto>> FetchCosecMonthlyAttendanceAsync();

        Task SyncBiometricForCompanyAsync(string biometricUrl);


    }
}
