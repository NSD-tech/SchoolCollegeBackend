using NewsletterEntity = SchoolCollege.Domain.Entities.Newsletter;
namespace SchoolCollege.Application.Features.Newsletter.GetById
{
    public class GetNewsletterByIdResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public NewsletterEntity? Data { get; set; }
    }
}