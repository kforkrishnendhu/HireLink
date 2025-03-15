namespace HireLink.Models.DTO
{
    public class LoginResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public object? RefreshToken { get; set; }
    } 
}

