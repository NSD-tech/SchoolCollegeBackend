using MediatR;
namespace SchoolCollege.Application.Features.Gallery.GetAll
{
    public class GetAllGalleryRequest : IRequest<GetAllGalleryResponse>
    {
        public string? Search { get; set; }
        public string? Category { get; set; }
        public string? MediaType { get; set; }
        public bool? IsFeatured { get; set; }
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}