
using MediatR;
using System;
using System.ComponentModel.DataAnnotations;

namespace SchoolCollege.Application.Features.Admission.Create
{
    public class CreateAdmissionRequest : IRequest<CreateAdmissionResponse>
    {
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? LastName { get; set; }

        [Required]
        [EmailAddress]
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

        [Range(typeof(decimal), "0", "100")]
        public decimal? PreviousPercentage { get; set; }

        public string? UserId { get; set; }
    }
}
