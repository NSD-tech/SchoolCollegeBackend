using GalleryEntity = SchoolCollege.Domain.Entities.Gallery;
namespace SchoolCollege.Application.Features.Gallery.GetById
{
    public class GetGalleryByIdResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public GalleryEntity? Data { get; set; }
    }
}