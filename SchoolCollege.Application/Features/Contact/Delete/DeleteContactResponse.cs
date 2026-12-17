namespace SchoolCollege.Application.Features.Contact.Delete
{
    public class DeleteContactResponse
    {
        public bool IsSuccess { get; set; }
        public string Id { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}