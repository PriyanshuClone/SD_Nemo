using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;

namespace SD.Nemo.WebAPI.Middlewares
{
    public class SalaryBiometricScheduler
    {
        private readonly IAttendanceSyncService _attendanceSyncService;
        private readonly IAttendanceRepository _attendanceRepo;

        public SalaryBiometricScheduler( IAttendanceSyncService attendanceSyncService , IAttendanceRepository attendanceRepo )
        {
            _attendanceSyncService = attendanceSyncService;
            _attendanceRepo = attendanceRepo;

        }

        public async Task ExecuteAsync()
        {
            var companies = await _attendanceRepo.GetCompaniesWithSalaryProcessTodayAsync();

            if (companies == null || companies.Count == 0)
            {
                Console.WriteLine($"[{DateTime.Now}] No company found with today's salary process date.");
                return; // exit job gracefully
            }

            foreach (var company in companies)
            {
                if (!string.IsNullOrWhiteSpace(company.BiometricUrl))
                {
                    try
                    {
                        await _attendanceSyncService.SyncBiometricForCompanyAsync(company.BiometricUrl);
                        Console.WriteLine($"[{DateTime.Now}] Synced data for company: {company.CompanyName}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error syncing company {company.CompanyName}: {ex.Message}");
                        // optionally log to DB or retry
                    }
                }
                else
                {
                    Console.WriteLine($"[{DateTime.Now}] Biometric URL missing for {company.CompanyName}");
                }
            }
        }

        //public async Task ExecuteAsync()
        //{
        //    //var companies = await _attendanceRepo.GetCompaniesWithSalaryProcessTodayAsync();

        //    //foreach (var company in companies)
        //    //{
        //    //    if (!string.IsNullOrEmpty(company.BiometricUrl))
        //    //    {
        //    //        await _attendanceSyncService.SyncBiometricForCompanyAsync(company.BiometricUrl);
        //    //    }
        //    //}
        //}
    }
}
