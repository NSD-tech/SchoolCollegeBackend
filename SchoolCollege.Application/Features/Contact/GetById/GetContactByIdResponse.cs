namespace SchoolCollege.Application.Features.Contact.GetById
{
    public class GetContactByIdResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Mobile { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string ContactMessage { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsReplied { get; set; }
        public DateTime? RepliedDate { get; set; }
        public string? AdminReply { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }
}