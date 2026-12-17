namespace SchoolCollege.Application.Features.Newsletter.Subscribe
{
    public class SubscribeNewsletterResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Id { get; set; }
        public Guid? UnsubscribeToken { get; set; }
    }
}