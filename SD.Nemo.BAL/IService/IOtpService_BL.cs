using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IOtpService_BL
    {
        Task SendOtpAsync(string email, string method);
        bool VerifyOtp(string email, string otp);
        Task SendEmailLinkAsync(string email, string firstName, string link);
        Task SendPasswordResetEmailAsync(string email, string resetLink);
        Task SendGenericEmailAsync(string email, string subject, string body);
    }
}
