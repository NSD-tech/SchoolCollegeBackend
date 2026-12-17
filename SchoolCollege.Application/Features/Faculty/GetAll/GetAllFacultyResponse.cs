using SchoolCollege.Domain.Entities;

namespace SchoolCollege.Application.Features.Faculty.GetAll
{
    public class GetAllFacultyResponse
    {
        public List<Faculty> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}