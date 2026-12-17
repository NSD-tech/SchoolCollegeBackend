using MediatR;
using System.ComponentModel.DataAnnotations;
namespace SchoolCollege.Application.Features.Facility.Update
{
    public class UpdateFacilityRequest : IRequest<UpdateFacilityResponse>
    {
        [Required] public string Id { get; set; } = string.Empty;
        [Required, MaxLength(150)] public string FacilityName { get; set; } = string.Empty;
        [Required, MaxLength(1000)] public string Description { get; set; } = string.Empty;
        [MaxLength(100)] public string? FacilityType { get; set; }
        [MaxLength(500)] public string? ImagePath { get; set; }
        [MaxLength(200)] public string? Location { get; set; }
        [MaxLength(100)] public string? AvailabilityTime { get; set; }
        [Range(0, int.MaxValue)] public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}