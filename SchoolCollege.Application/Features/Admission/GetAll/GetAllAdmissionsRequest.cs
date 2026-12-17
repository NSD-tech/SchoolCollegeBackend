
using MediatR;

namespace SchoolCollege.Application.Features.Admission.GetAll
{
    public class GetAllAdmissionsRequest
        : IRequest<GetAllAdmissionsResponse>
    {
        public string? Search { get; set; }

        public string? ApplicationStatus { get; set; }

        public bool? IsActive { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
