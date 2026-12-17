using MediatR;
namespace SchoolCollege.Application.Features.NewsEvent.GetAll
{
    public class GetAllNewsEventsRequest : IRequest<GetAllNewsEventsResponse>
    {
        public string? Search { get; set; }
        public string? Category { get; set; }
        public bool? IsPublished { get; set; }
        public bool? IsFeatured { get; set; }
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}