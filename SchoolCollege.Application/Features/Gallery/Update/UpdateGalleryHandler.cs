using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Gallery.Update
{
    public class UpdateGalleryHandler : IRequestHandler<UpdateGalleryRequest, UpdateGalleryResponse>
    {
        private readonly IGalleryRepository _repository;
        public UpdateGalleryHandler(IGalleryRepository repository) => _repository = repository;
        public async Task<UpdateGalleryResponse> Handle(UpdateGalleryRequest request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetByIdAsync(request.Id);
            if (item == null) return new UpdateGalleryResponse { IsSuccess = false, Message = "Gallery item not found." };
            item.Title = request.Title.Trim(); item.Description = request.Description?.Trim();
            item.MediaPath = request.MediaPath.Trim(); item.MediaType = request.MediaType.Trim();
            item.Category = request.Category?.Trim(); item.EventName = request.EventName?.Trim();
            item.EventDate = request.EventDate; item.IsFeatured = request.IsFeatured;
            item.DisplayOrder = request.DisplayOrder; item.IsActive = request.IsActive;
            item.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(item);
            return new UpdateGalleryResponse { IsSuccess = true, Message = "Gallery item updated successfully." };
        }
    }
}