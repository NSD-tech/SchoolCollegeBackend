
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolCollege.Domain.Entities
{
    [Table("Courses")]
    public class Course : BaseEntity
    {
        [Required]
        [MaxLength(150)]
        public string CourseName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? CourseCode { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Department { get; set; }

        [MaxLength(50)]
        public string? Duration { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Fees { get; set; }

        [MaxLength(500)]
        public string? Eligibility { get; set; }

        [MaxLength(500)]
        public string? ImagePath { get; set; }

        public int TotalSeats { get; set; }

        public bool IsAdmissionOpen { get; set; } = true;
    }
}
