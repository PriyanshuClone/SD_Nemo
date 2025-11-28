namespace SD.Nemo.BAL.DtoModels
{
    public class ForgotPasswordResponseDto
    {
        public bool IsSuccessful { get; set; }
        public string? Message { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}

