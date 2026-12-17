using SchoolCollege.Domain.Entities;

namespace SchoolCollege.Application.Features.Faculty.GetById
{
    public class GetFacultyByIdResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public Faculty? Data { get; set; }
    }
}