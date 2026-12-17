namespace SchoolCollege.Application.Features.Course.Delete
{
    public class DeleteCourseResponse
    {
        public bool IsSuccess { get; set; }
        public string Id { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}