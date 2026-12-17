namespace SchoolCollege.Application.Features.User.GetById
{
    public class GetUserByIdResponse
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;

        public string? LastName { get; set; }

        public string Email { get; set; } = string.Empty;

        public string? Mobile { get; set; }

        public string Role { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Country { get; set; }

        public string? PostalCode { get; set; }

        public string? Gender { get; set; }

        public bool IsActive { get; set; }
    }
}