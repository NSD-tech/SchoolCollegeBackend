using MediatR;
namespace SchoolCollege.Application.Features.Gallery.GetById
{
    public class GetGalleryByIdRequest : IRequest<GetGalleryByIdResponse> { public string Id { get; set; } = string.Empty; }
}