using System;

namespace SD.Nemo.BAL.DtoModels
{
    public class VerifyTwoFactorDto
    {
        public string Email { get; set; }
        public string Code { get; set; }
    }

    public class SetTwoFactorDto
    {
        public string Email { get; set; }
        public bool Enabled { get; set; }
    }
}
