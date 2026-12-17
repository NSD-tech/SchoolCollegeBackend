namespace SchoolCollege.Application.Features.Course.Create
{
    public class CreateCourseResponse
    {
        public string Id { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string? CourseCode { get; set; }
        public decimal Fees { get; set; }
        public bool IsAdmissionOpen { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}