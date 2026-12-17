namespace SchoolCollege.Application.Features.User.Login
{
    public class LoginResponse
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Mobile { get; set; }
        public string Role { get; set; } = string.Empty;
        public string? AccessToken { get; set; }
        public string? TokenType { get; set; }
        public DateTime? ExpiresAtUtc { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
