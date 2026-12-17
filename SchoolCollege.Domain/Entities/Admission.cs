
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolCollege.Domain.Entities
{
    [Table("Admissions")]
    public class Admission : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? LastName { get; set; }

        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Mobile { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string CourseName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(200)]
        public string? FatherName { get; set; }

        [MaxLength(200)]
        public string? MotherName { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(100)]
        public string? State { get; set; }

        [MaxLength(10)]
        public string? PostalCode { get; set; }

        [MaxLength(50)]
        public string? PreviousQualification { get; set; }

        public decimal? PreviousPercentage { get; set; }

        [MaxLength(30)]
        public string ApplicationStatus { get; set; } = "Pending";

        public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string? DocumentPath { get; set; }

        public string? UserId { get; set; }
    }
}
