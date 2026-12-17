using NewsEventEntity = SchoolCollege.Domain.Entities.NewsEvent;
namespace SchoolCollege.Application.Features.NewsEvent.GetAll
{
    public class GetAllNewsEventsResponse
    {
        public List<NewsEventEntity> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}