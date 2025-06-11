namespace SD.Nemo.BAL.DtoModels
{
    public class LoginResponseDto
    {
        public string? Token { get; set; }
        public string? Errors { get; set; }

        public EmployeeDto? Employee { get; set; }
       // public ICollection<EmployeeRoleLoginDto?> employeeRoleLoginDtos { get; set; }

    }
}
