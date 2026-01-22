using System.Collections.Generic;

namespace SD.Nemo.BAL.DtoModels
{
    public class BulkActionResponseDto
    {
        public string Email { get; set; }
        public bool IsSuccessful { get; set; }
        public string Message { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }
}
