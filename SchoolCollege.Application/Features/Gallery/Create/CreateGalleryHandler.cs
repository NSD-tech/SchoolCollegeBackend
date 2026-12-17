using MediatR;
using SchoolCollege.Application.Repository;
using GalleryEntity = SchoolCollege.Domain.Entities.Gallery;
namespace SchoolCollege.Application.Features.Gallery.Create
{
    public class CreateGalleryHandler : IRequestHandler<CreateGalleryRequest, CreateGalleryResponse>
    {
        private readonly IGalleryRepository _repository;
        public CreateGalleryHandler(IGalleryRepository repository) => _repository = repository;
        public async Task<CreateGalleryResponse> Handle(CreateGalleryRequest request, CancellationToken cancellationToken)
        {
            var item = new GalleryEntity {
                Title = request.Title.Trim(), Description = request.Description?.Trim(),
                MediaPath = request.MediaPath.Trim(), MediaType = request.MediaType.Trim(),
                Category = request.Category?.Trim(), EventName = request.EventName?.Trim(),
                EventDate = request.EventDate, IsFeatured = request.IsFeatured,
                DisplayOrder = request.DisplayOrder, CreatedDate = DateTime.UtcNow, IsActive = true
            };
            await _repository.AddAsync(item);
            return new CreateGalleryResponse { Id = item.Id, Title = item.Title, MediaPath = item.MediaPath, Message = "Gallery item created successfully." };
        }
    }
}