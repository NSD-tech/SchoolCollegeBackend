using MediatR;
using System.ComponentModel.DataAnnotations;
namespace SchoolCollege.Application.Features.Gallery.Create
{
    public class CreateGalleryRequest : IRequest<CreateGalleryResponse>
    {
        [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
        [MaxLength(1000)] public string? Description { get; set; }
        [Required, MaxLength(500)] public string MediaPath { get; set; } = string.Empty;
        [Required, MaxLength(30)] public string MediaType { get; set; } = "Image";
        [MaxLength(100)] public string? Category { get; set; }
        [MaxLength(100)] public string? EventName { get; set; }
        public DateTime? EventDate { get; set; }
        public bool IsFeatured { get; set; }
        [Range(0, int.MaxValue)] public int DisplayOrder { get; set; }
    }
}