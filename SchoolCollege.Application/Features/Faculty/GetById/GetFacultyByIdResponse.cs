using FacultyEntity = SchoolCollege.Domain.Entities.Faculty;

namespace SchoolCollege.Application.Features.Faculty.GetById
{
    public class GetFacultyByIdResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public FacultyEntity? Data { get; set; }
    }
}