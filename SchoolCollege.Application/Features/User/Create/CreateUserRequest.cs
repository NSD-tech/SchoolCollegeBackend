using MediatR;

namespace SchoolCollege.Application.Features.User.Create
{
    public class CreateUserRequest : IRequest<CreateUserResponse>
    {
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Mobile { get; set; }
        public string Password { get; set; } = string.Empty;
        public string? Role { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
    }
}