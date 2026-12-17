using FacultyEntity = SchoolCollege.Domain.Entities.Faculty;

namespace SchoolCollege.Application.Features.Faculty.GetAll
{
    public class GetAllFacultyResponse
    {
        public List<FacultyEntity> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}