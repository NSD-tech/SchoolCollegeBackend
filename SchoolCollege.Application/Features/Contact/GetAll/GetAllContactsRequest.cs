using MediatR;

namespace SchoolCollege.Application.Features.Contact.GetAll
{
    public class GetAllContactsRequest : IRequest<GetAllContactsResponse>
    {
        public string? Search { get; set; }
        public string? Status { get; set; }
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}