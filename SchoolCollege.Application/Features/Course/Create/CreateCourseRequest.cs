using MediatR;
using System.ComponentModel.DataAnnotations;

namespace SchoolCollege.Application.Features.Course.Create
{
    public class CreateCourseRequest : IRequest<CreateCourseResponse>
    {
        [Required, MaxLength(150)]
        public string CourseName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? CourseCode { get; set; }
        [Required, MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? Department { get; set; }
        [MaxLength(50)]
        public string? Duration { get; set; }
        [Range(0, 999999999)]
        public decimal Fees { get; set; }
        [MaxLength(500)]
        public string? Eligibility { get; set; }
        [MaxLength(500)]
        public string? ImagePath { get; set; }
        [Range(0, int.MaxValue)]
        public int TotalSeats { get; set; }
        public bool IsAdmissionOpen { get; set; } = true;
    }
}