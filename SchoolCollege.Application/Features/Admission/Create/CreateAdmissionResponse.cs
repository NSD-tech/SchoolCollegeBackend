
using System;

namespace SchoolCollege.Application.Features.Admission.Create
{
    public class CreateAdmissionResponse
    {
        public string Id { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string CourseName { get; set; } = string.Empty;

        public string ApplicationStatus { get; set; } = string.Empty;

        public DateTime ApplicationDate { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
