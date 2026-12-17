namespace SchoolCollege.Application.Features.Faculty.Create
{
    public class CreateFacultyResponse
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string? Department { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}