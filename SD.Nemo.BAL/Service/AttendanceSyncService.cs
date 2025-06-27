using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class AttendanceSyncService : IAttendanceSyncService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IAttendanceRepository _attendanceRepo;

        public AttendanceSyncService(IHttpClientFactory httpClientFactory, IAttendanceRepository attendanceRepo)
        {
            _httpClientFactory = httpClientFactory;
            _attendanceRepo = attendanceRepo;
        }



        public async Task<bool> SyncMonthlyAttendanceAsync()
        {
            //    string monthYear = DateTime.Now.AddMonths(-1).ToString("MMyyyy");

            var client = _httpClientFactory.CreateClient("CosecClient");
            var url = "api.svc/v2/attendence-monthly?action=get;range=organisation;id=1";
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();


            //    var response = await client.GetAsync($"api/monthly-attendance?month={monthYear}");
            //    response.EnsureSuccessStatusCode();

            var rawText = await response.Content.ReadAsStringAsync();

            var lines = rawText.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            var attendanceEntities = new List<EmployeeAttendance>();

            foreach (var line in lines)
            {
                if (line.StartsWith("UserID") || line.StartsWith("<EOT")) continue;

                var parts = line.Split('|');
                if (parts.Length < 9) continue;
                var employeeId = await _attendanceRepo.GetEmployeeIdFromUserId(parts[0]);

                if (employeeId == Guid.Empty) continue;

                try
                {
                    var entity = new EmployeeAttendance
                    {
                        //EmployeeCode = parts[0],
                        //EmployeeName = parts[1],
                        //AttendanceYear = int.Parse(parts[2]),
                        //AttendanceMonth = int.Parse(parts[3]),
                        //PresentDays = float.Parse(parts[4]),
                        //AbsentDays = float.Parse(parts[5]),
                        //WorkTime = parts[6],
                        //PaidLeave = float.Parse(parts[7]),
                        //TotalDays = float.Parse(parts[8]),


                        //EmployeeId = employeeId,
                        //AttendanceYear = (string)item.PYEAR,
                        //AttendanceMonth = item.PMONTH,
                        //PresentDays = item.PRDAYS,
                        //AbsentDays = item.ABDAYS,
                        //Holidays = item.PHDDAYS,
                        //WeekOffDays = item.WODAYS,
                        //LeavesAvailed = item.PLDAYS,
                        //TotalDaysPayable = (item.PRDAYS + item.PHDDAYS + item.WODAYS),
                        //Statu = 1,
                        CreatedDate = DateTime.UtcNow
                    };

                    attendanceEntities.Add(entity);
                }
                catch
                {
                    // log and continue
                }
            }

            return await _attendanceRepo.SaveAttendanceListAsync(attendanceEntities);
        }





        public async Task<List<CosecAttendanceDto>> FetchCosecMonthlyAttendanceAsync()
        {
            var client = _httpClientFactory.CreateClient("CosecClient");

            var url = "api.svc/v2/attendence-monthly?action=get;range=organisation;id=1";

            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var rawText = await response.Content.ReadAsStringAsync();

            var lines = rawText.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            var attendanceList = new List<CosecAttendanceDto>();

            foreach (var line in lines)
            {
                if (line.StartsWith("UserID") || line.StartsWith("<EOT")) continue;

                var parts = line.Split('|');
                if (parts.Length < 9) continue;

                try
                {
                    attendanceList.Add(new CosecAttendanceDto
                    {
                        //UserID = parts[0],
                        //UserName = parts[1],
                        //PYear = int.Parse(parts[2]),
                        //PMonth = int.Parse(parts[3]),
                        //PRDays = float.Parse(parts[4]),
                        //ABDays = float.Parse(parts[5]),
                        //WorkTime_HHMM = parts[6],
                        //PLDays = float.Parse(parts[7]),
                        //TRDays = float.Parse(parts[8])
                    });
                }
                catch
                {
                    // Log or ignore invalid lines
                }
            }

            return attendanceList;
        }






        //public async Task SyncMonthlyAttendanceAsync()
        //{
        //    string monthYear = DateTime.Now.AddMonths(-1).ToString("MMyyyy");

        //    var client = _httpClientFactory.CreateClient("CosecClient");

        //    var response = await client.GetAsync($"api/monthly-attendance?month={monthYear}");
        //    response.EnsureSuccessStatusCode();

        //    var cosecData = await response.Content.ReadFromJsonAsync<List<CosecAttendanceDto>>();

        //    foreach (var item in cosecData)
        //    {
        //        var employeeId = await _attendanceRepo.GetEmployeeIdFromUserId(item.UserID);

        //        if (employeeId == Guid.Empty) continue;

        //        var attendance = new EmployeeAttendance
        //        {
        //            //EmployeeId = employeeId,
        //            //AttendanceYear = (string)item.PYEAR,
        //            //AttendanceMonth = item.PMONTH,
        //            //PresentDays = item.PRDAYS,
        //            //AbsentDays = item.ABDAYS,
        //            //Holidays = item.PHDDAYS,
        //            //WeekOffDays = item.WODAYS,
        //            //LeavesAvailed = item.PLDAYS,
        //            //TotalDaysPayable = (item.PRDAYS + item.PHDDAYS + item.WODAYS),
        //            //Statu = 1,
        //            CreatedDate = DateTime.UtcNow
        //        };

        //        await _attendanceRepo.SaveAttendanceAsync(attendance);
        //    }
        //}


        public async Task SyncBiometricForCompanyAsync(string biometricUrl)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(biometricUrl);

            if (response.IsSuccessStatusCode)
            {
                // Optional: parse and log or save data
                var data = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Synced data from: {biometricUrl}");
            }
            else
            {
                Console.WriteLine($"Failed to sync: {biometricUrl}");
            }
        }

    }


}
