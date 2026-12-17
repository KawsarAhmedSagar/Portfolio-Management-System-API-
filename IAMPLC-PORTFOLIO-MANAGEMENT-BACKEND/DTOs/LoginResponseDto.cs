namespace PortfolioManagement.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public bool PasswordUpToDate { get; set; }
    }
}
