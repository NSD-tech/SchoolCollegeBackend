namespace SchoolCollege.Application.Features.Course.GetById
{
    public class GetCourseByIdResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string? CourseCode { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? Department { get; set; }
        public string? Duration { get; set; }
        public decimal Fees { get; set; }
        public string? Eligibility { get; set; }
        public string? ImagePath { get; set; }
        public int TotalSeats { get; set; }
        public bool IsAdmissionOpen { get; set; }
        public bool IsActive { get; set; }
    }
}