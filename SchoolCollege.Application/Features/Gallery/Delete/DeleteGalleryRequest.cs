using MediatR;
namespace SchoolCollege.Application.Features.Gallery.Delete
{
    public class DeleteGalleryRequest : IRequest<DeleteGalleryResponse> { public string Id { get; set; } = string.Empty; }
}