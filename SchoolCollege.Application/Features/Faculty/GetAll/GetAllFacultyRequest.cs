using MediatR;

namespace SchoolCollege.Application.Features.Faculty.GetAll
{
    public class GetAllFacultyRequest : IRequest<GetAllFacultyResponse>
    {
        public string? Search { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}