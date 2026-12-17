using MediatR;

namespace SchoolCollege.Application.Features.Course.GetAll
{
    public class GetAllCoursesRequest : IRequest<GetAllCoursesResponse>
    {
        public string? Search { get; set; }
        public string? Department { get; set; }
        public bool? IsAdmissionOpen { get; set; }
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}