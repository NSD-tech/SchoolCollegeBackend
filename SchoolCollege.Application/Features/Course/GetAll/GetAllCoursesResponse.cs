namespace SchoolCollege.Application.Features.Course.GetAll
{
    public class GetAllCoursesResponse
    {
        public List<CourseItemResponse> Courses { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
    public class CourseItemResponse
    {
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
        public DateTime CreatedDate { get; set; }
    }
}