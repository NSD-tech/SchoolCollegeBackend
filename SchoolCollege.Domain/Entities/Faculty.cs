
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolCollege.Domain.Entities
{
    [Table("Faculty")]
    public class Faculty : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? LastName { get; set; }

        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Mobile { get; set; }

        [Required]
        [MaxLength(150)]
        public string Designation { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Department { get; set; }

        [MaxLength(200)]
        public string? Qualification { get; set; }

        public int? ExperienceYears { get; set; }

        [MaxLength(1000)]
        public string? Biography { get; set; }

        [MaxLength(500)]
        public string? ProfileImage { get; set; }

        [MaxLength(100)]
        public string? Specialization { get; set; }

        [MaxLength(500)]
        public string? LinkedInUrl { get; set; }

        [MaxLength(500)]
        public string? OtherProfileUrl { get; set; }

        public int DisplayOrder { get; set; }
    }
}
