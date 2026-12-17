using MediatR;
namespace SchoolCollege.Application.Features.Newsletter.GetAll
{
    public class GetAllNewslettersRequest : IRequest<GetAllNewslettersResponse>
    {
        public string? Search { get; set; }
        public bool? IsSubscribed { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}