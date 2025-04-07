namespace SD.Nemo.BAL.DtoModels
{
    public class LoginResponseDto
    {
        public EmployeeDto? Employee { get; set; }
        //public ICollection<EmployeeRoleLoginDto?> employeeRoleLoginDtos { get; set; }

        public string? Token { get; set; }
        public string? Errors { get; set; }
    }
}
