using Biometric.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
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

            try
            {
                var results = new List<object>();

                foreach (var dto in dtos)
                {
                    if (dto == null || string.IsNullOrEmpty(dto.DeviceId) || string.IsNullOrEmpty(dto.JsonData))
                    {
                        continue; // Skip invalid dto or handle as needed
                    }

                    var cmdTrans = new FKWebCmdTrans();
                    byte[] strParam;
                    cmdTrans.CreateBSCommBufferFromString(dto.JsonData, out strParam);
                    string transId = FKWebTools.MakeCmd(
                        Database.GetConnection(),
                        "SET_USER_INFO",
                        dto.DeviceId,
                        strParam);

                    results.Add(new { DeviceId = dto.DeviceId, Success = true, TransactionId = transId });
                }

                return Ok(results);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

    }

}