using Biometric.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Http;

namespace Biometric.Controllers
{
    public class BiometricController : ApiController
    {
        [HttpPost]
        [Route("api/biometric/upload")]
        public IHttpActionResult UploadMultiple([FromBody] List<EmployeeDto> dtos)
        {
            if (dtos == null || !dtos.Any())
                return BadRequest("Employee data is required.");

            string hrmConStr = "Server=20.244.42.97,1433;Database=FovesttaCommon;User Id=sdnemo;Password=Sprint@97202070;TrustServerCertificate=True;Encrypt=False";
            var results = new List<object>();

            try
            {
                using (var cn = new SqlConnection(hrmConStr))
                {
                    cn.Open();
                    var deviceBioIndexes = new Dictionary<string, int>();

                    foreach (var dto in dtos)
                    {
                        if (dto == null || string.IsNullOrEmpty(dto.DeviceId))
                            continue;

                        string deviceId = dto.DeviceId;
                        string employeeCode = dto.EmployeeCode;

                        // 1. Get SourceID (Guid) from AttendenceSources where Type = deviceId
                        Guid? sourceId = null;
                        using (var cmdSource = new SqlCommand("SELECT TOP 1 SourceID FROM ourt.AttendenceSources WHERE Type = @deviceId", cn))
                        {
                            cmdSource.Parameters.AddWithValue("@deviceId", deviceId);
                            var obj = cmdSource.ExecuteScalar();
                            if (obj is Guid guid)
                                sourceId = guid;
                            else
                                sourceId = obj == DBNull.Value || obj == null ? (Guid?)null : Guid.Parse(obj.ToString());
                        }
                        if (!sourceId.HasValue)
                        {
                            results.Add(new { DeviceId = deviceId, EmployeeCode = employeeCode, Success = false, Message = "Unknown DeviceId" });
                            continue;
                        }

                        // 2. Get EmployeeId (Guid) from EmployeeBasicDetailes by EmployeeCode
                        Guid? employeeId = null;
                        using (var cmdEmp = new SqlCommand("SELECT TOP 1 EmployeeId FROM ourt.EmployeeBasicDetailes WHERE EmployeeCode = @empCode", cn))
                        {
                            cmdEmp.Parameters.AddWithValue("@empCode", employeeCode);
                            var obj = cmdEmp.ExecuteScalar();
                            if (obj is Guid guid)
                                employeeId = guid;
                            else
                                employeeId = obj == DBNull.Value || obj == null ? (Guid?)null : Guid.Parse(obj.ToString());
                        }
                        if (!employeeId.HasValue)
                        {
                            results.Add(new { DeviceId = deviceId, EmployeeCode = employeeCode, Success = false, Message = "Unknown EmployeeCode" });
                            continue;
                        }

                        // 3. Check existing BiometricCode for this employee & sourceId
                        string bioCode = null;
                        using (var cmdCheck = new SqlCommand("SELECT TOP 1 BiometricCode FROM ourt.EmployeeAttendanceSources WHERE EmployeeId = @empId AND SourceID = @srcId", cn))
                        {
                            cmdCheck.Parameters.AddWithValue("@empId", employeeId.Value);
                            cmdCheck.Parameters.AddWithValue("@srcId", sourceId.Value);
                            var obj = cmdCheck.ExecuteScalar();
                            bioCode = obj == DBNull.Value || obj == null ? null : obj.ToString().Trim();
                        }

                        // 4. Assign new BiometricCode if none exists
                        if (string.IsNullOrEmpty(bioCode))
                        {
                            if (!deviceBioIndexes.TryGetValue(deviceId, out int nextBioId))
                            {
                                nextBioId = GetLastUserIndex(cn, sourceId.Value);
                            }
                            bioCode = nextBioId.ToString("D8");
                            deviceBioIndexes[deviceId] = nextBioId + 1;

                            // 5. Upsert: check if record exists
                            bool exists = false;
                            using (var cmdExist = new SqlCommand("SELECT COUNT(1) FROM ourt.EmployeeAttendanceSources WHERE EmployeeId = @empId AND SourceID = @srcId", cn))
                            {
                                cmdExist.Parameters.AddWithValue("@empId", employeeId.Value);
                                cmdExist.Parameters.AddWithValue("@srcId", sourceId.Value);
                                exists = (int)cmdExist.ExecuteScalar() > 0;
                            }

                            if (exists)
                            {
                                using (var updateCmd = new SqlCommand(@"UPDATE ourt.EmployeeAttendanceSources SET BiometricCode = @bioCode, ModifiedDate = GETDATE() WHERE EmployeeId = @empId AND SourceID = @srcId", cn))
                                {
                                    updateCmd.Parameters.AddWithValue("@bioCode", bioCode);
                                    updateCmd.Parameters.AddWithValue("@empId", employeeId.Value);
                                    updateCmd.Parameters.AddWithValue("@srcId", sourceId.Value);
                                    updateCmd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                Guid attendanceId = Guid.NewGuid(); // Generate PK
                                using (var insertCmd = new SqlCommand(@"
                                    INSERT INTO ourt.EmployeeAttendanceSources
                                    (EmployeeAttendanceSouceId, EmployeeId, SourceID, BiometricCode, CreatedDate, ModifiedDate, CreatedBy, ModifiedBy)
                                    VALUES (@eaid, @empId, @srcId, @bioCode, GETDATE(), GETDATE(), 'system', 'system')", cn))
                                {
                                    insertCmd.Parameters.AddWithValue("@eaid", attendanceId);
                                    insertCmd.Parameters.AddWithValue("@empId", employeeId.Value);
                                    insertCmd.Parameters.AddWithValue("@srcId", sourceId.Value);
                                    insertCmd.Parameters.AddWithValue("@bioCode", bioCode);
                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // 6. Update JSON payload with BiometricCode
                        var jsonObj = JObject.Parse(dto.JsonData ?? "{}");
                        jsonObj["user_id"] = bioCode;
                        dto.JsonData = jsonObj.ToString(Newtonsoft.Json.Formatting.None);

                        // 7. Proceed with upload to biometric device system
                        var cmdTrans = new FKWebCmdTrans();
                        byte[] strParam;
                        cmdTrans.CreateBSCommBufferFromString(dto.JsonData, out strParam);
                        string transId = FKWebTools.MakeCmd(
                            Database.GetConnection(),
                            "SET_USER_INFO",
                            deviceId,
                            strParam);
                        results.Add(new { DeviceId = deviceId, EmployeeCode = employeeCode, BiometricCode = bioCode, Success = true, TransactionId = transId });
                    }
                }
                return Ok(results);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // Get max BiometricCode (int) for device SourceID, then return next index
        private int GetLastUserIndex(SqlConnection cn, Guid sourceId)
        {
            string sql = "SELECT MAX(CAST(BiometricCode AS INT)) FROM ourt.EmployeeAttendanceSources WHERE SourceID = @srcId";
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@srcId", sourceId);
                var result = cmd.ExecuteScalar();
                if (result == DBNull.Value || result == null)
                    return 1;
                int maxId = Convert.ToInt32(result);
                return maxId + 1;
            }
        }
    }
}
