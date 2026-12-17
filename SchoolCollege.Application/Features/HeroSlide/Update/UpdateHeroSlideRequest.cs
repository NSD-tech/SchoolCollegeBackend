using MediatR;
using System.ComponentModel.DataAnnotations;
namespace SchoolCollege.Application.Features.HeroSlide.Update
{
    public class UpdateHeroSlideRequest : IRequest<UpdateHeroSlideResponse>
    {
        [Required] public string Id { get; set; } = string.Empty;
        [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
        [MaxLength(500)] public string? SubTitle { get; set; }
        [MaxLength(1000)] public string? Description { get; set; }
        [Required, MaxLength(500)] public string ImagePath { get; set; } = string.Empty;
        [MaxLength(200)] public string? ButtonText { get; set; }
        [MaxLength(500)] public string? ButtonUrl { get; set; }
        public bool IsActiveSlide { get; set; } = true;
        [Range(0, int.MaxValue)] public int DisplayOrder { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}