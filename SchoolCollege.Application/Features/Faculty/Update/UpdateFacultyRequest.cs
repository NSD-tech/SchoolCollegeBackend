using MediatR;
using System.ComponentModel.DataAnnotations;

namespace SchoolCollege.Application.Features.Faculty.Update
{
    public class UpdateFacultyRequest : IRequest<UpdateFacultyResponse>
    {
        [Required] public string Id { get; set; } = string.Empty;
        [Required, MaxLength(100)] public string FirstName { get; set; } = string.Empty;
        [MaxLength(100)] public string? LastName { get; set; }
        [Required, EmailAddress, MaxLength(150)] public string Email { get; set; } = string.Empty;
        [Phone, MaxLength(20)] public string? Mobile { get; set; }
        [Required, MaxLength(150)] public string Designation { get; set; } = string.Empty;
        [MaxLength(100)] public string? Department { get; set; }
        [MaxLength(200)] public string? Qualification { get; set; }
        [Range(0, 80)] public int? ExperienceYears { get; set; }
        [MaxLength(1000)] public string? Biography { get; set; }
        [MaxLength(500)] public string? ProfileImage { get; set; }
        [MaxLength(100)] public string? Specialization { get; set; }
        [Url, MaxLength(500)] public string? LinkedInUrl { get; set; }
        [Url, MaxLength(500)] public string? OtherProfileUrl { get; set; }
        [Range(0, int.MaxValue)] public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}