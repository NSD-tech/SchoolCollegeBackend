using GalleryEntity = SchoolCollege.Domain.Entities.Gallery;
namespace SchoolCollege.Application.Features.Gallery.GetAll
{
    public class GetAllGalleryResponse
    {
        public List<GalleryEntity> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}