using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using SD.Nemo.DAL.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using System.Text;
using System.Threading.Tasks;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.BAL.Service
{
    public class OtpService_BL : IOtpService_BL
    {
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _config;
        private readonly IAccountService_DL _accountService_DL;

        public OtpService_BL(IMemoryCache cache, IConfiguration config, IAccountService_DL accountService_DL)
        {
            _cache = cache;
            _config = config;
            _accountService_DL = accountService_DL;
        }

        public async Task SendOtpAsync(string email, string method)
        {
            var otp = new Random().Next(100000, 999999).ToString();
            _cache.Set($"OTP_{email}", otp, TimeSpan.FromMinutes(5));

            if (method.ToLower() == "email")
            {
                await SendEmailOtpAsync(email, otp);
            }
            else if (method.ToLower() == "whatsapp")
            {
                await SendWhatsappOtpAsync(email, otp);
            }
            else
            {
                throw new Exception("Invalid OTP method.");
            }
        }

        public bool VerifyOtp(string email, string otp)
        {
            if (_cache.TryGetValue($"OTP_{email}", out string storedOtp))
            {
                return storedOtp == otp;
            }
            return false;
        }

        private async Task SendEmailOtpAsync(string email, string otp)
        {
            var smtpSection = _config.GetSection("Smtp");
            using var smtp = new SmtpClient(smtpSection["Host"], int.Parse(smtpSection["Port"]))
            {
                Credentials = new NetworkCredential(smtpSection["Username"], smtpSection["Password"]),
                EnableSsl = true
            };

            var mail = new MailMessage(smtpSection["FromEmail"], email)
            {
                Subject = "Your OTP Code",
                Body = $"Your OTP is {otp}. It will expire in 5 minutes."
            };

            await smtp.SendMailAsync(mail);
        }






        private async Task SendWhatsappOtpAsync(string email, string otp)
        {
            var emp = await _accountService_DL.getEmployeeBasicData(email);
            var rawPhone = emp?.EmployeeContactDetails?.FirstOrDefault()?.PrimaryMobileNo;

            if (string.IsNullOrEmpty(rawPhone))
                throw new Exception("No phone number found for WhatsApp OTP.");

            // prepend +91 if missing
            var phone = rawPhone.StartsWith("+") ? rawPhone : $"+91{rawPhone}";

            var twilioSection = _config.GetSection("Twilio");
            TwilioClient.Init(twilioSection["AccountSid"], twilioSection["AuthToken"]);

            await MessageResource.CreateAsync(
                body: $"Your OTP is {otp}. It will expire in 5 minutes.",
                from: new Twilio.Types.PhoneNumber(twilioSection["FromNumber"]),
                to: new Twilio.Types.PhoneNumber($"whatsapp:{phone}")
            );
        }

        public async Task SendEmailLinkAsync(string email, string firstName, string link)
        {
            var smtpSection = _config.GetSection("Smtp");
            using var smtp = new SmtpClient(smtpSection["Host"], int.Parse(smtpSection["Port"]))
            {
                Credentials = new NetworkCredential(smtpSection["Username"], smtpSection["Password"]),
                EnableSsl = true
            };

            var mail = new MailMessage(smtpSection["FromEmail"], email)
            {
                Subject = "Account Verification",
                Body = $"Hello {firstName},<br/><br/>{link.Replace("\n", "<br/>")}<br/><br/><b>This link will expire in 24 hours.</b>",
                IsBodyHtml = true
            };

            await smtp.SendMailAsync(mail);
        }



        public async Task SendPasswordResetEmailAsync(string email, string resetLink)
        {
            var smtpSection = _config.GetSection("Smtp");
            using var smtp = new SmtpClient(smtpSection["Host"], int.Parse(smtpSection["Port"]))
            {
                Credentials = new NetworkCredential(smtpSection["Username"], smtpSection["Password"]),
                EnableSsl = true
            };

            var mail = new MailMessage(smtpSection["FromEmail"], email)
            {
                Subject = "Password Reset Request",
                Body = $"Please reset your password by clicking this link: {resetLink}",
                IsBodyHtml = true
            };

            await smtp.SendMailAsync(mail);
        }
        public async Task SendGenericEmailAsync(string email, string subject, string body)
        {
            var smtpSection = _config.GetSection("Smtp");
            using var smtp = new SmtpClient(smtpSection["Host"], int.Parse(smtpSection["Port"]))
            {
                Credentials = new NetworkCredential(smtpSection["Username"], smtpSection["Password"]),
                EnableSsl = true
            };

            var mail = new MailMessage(smtpSection["FromEmail"], email)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            await smtp.SendMailAsync(mail);
        }
    }


}



