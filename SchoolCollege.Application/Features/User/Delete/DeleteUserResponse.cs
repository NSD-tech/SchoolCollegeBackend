namespace SchoolCollege.Application.Features.User.Delete
{
    public class DeleteUserResponse
    {
        public string Id { get; set; } = string.Empty;

        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}       