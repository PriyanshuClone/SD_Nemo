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
        public IHttpActionResult Upload(EmployeeDto dto)
        {
            try
            {
                var cmdTrans = new FKWebCmdTrans();
                byte[] strParam;
                cmdTrans.CreateBSCommBufferFromString(dto.JsonData, out strParam);

                string transId = FKWebTools.MakeCmd(
                    Database.GetConnection(),
                    "SET_USER_INFO",
                    dto.DeviceId,
                    strParam);

                return Ok(new { Success = true, TransactionId = transId });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }

}