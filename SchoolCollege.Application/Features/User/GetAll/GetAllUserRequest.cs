
using MediatR;

namespace SchoolCollege.Application.Features.User.GetAll
{
    public class GetAllUsersRequest : IRequest<GetAllUsersResponse>
    {
        public string? Search { get; set; }

        public bool? IsActive { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
