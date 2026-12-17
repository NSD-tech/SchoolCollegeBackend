
using System;

namespace SchoolCollege.Application.Features.Admission.GetById
{
    public class GetAdmissionByIdResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Id { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string? LastName { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Mobile { get; set; } = string.Empty;

        public string CourseName { get; set; } = string.Empty;

        public string? Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string? FatherName { get; set; }

        public string? MotherName { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? PostalCode { get; set; }

        public string? PreviousQualification { get; set; }

        public decimal? PreviousPercentage { get; set; }

        public string ApplicationStatus { get; set; } = string.Empty;

        public DateTime ApplicationDate { get; set; }

        public bool IsActive { get; set; }

        public string? UserId { get; set; }
    }
}
