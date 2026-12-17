using NewsletterEntity = SchoolCollege.Domain.Entities.Newsletter;
namespace SchoolCollege.Application.Features.Newsletter.GetAll
{
    public class GetAllNewslettersResponse
    {
        public List<NewsletterEntity> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}