using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Gallery.Delete
{
    public class DeleteGalleryHandler : IRequestHandler<DeleteGalleryRequest, DeleteGalleryResponse>
    {
        private readonly IGalleryRepository _repository;
        public DeleteGalleryHandler(IGalleryRepository repository) => _repository = repository;
        public async Task<DeleteGalleryResponse> Handle(DeleteGalleryRequest request, CancellationToken cancellationToken)
        {
            var deleted = await _repository.DeleteAsync(request.Id);
            return deleted
                ? new DeleteGalleryResponse { IsSuccess = true, Message = "Gallery item deactivated successfully." }
                : new DeleteGalleryResponse { IsSuccess = false, Message = "Gallery item not found or already inactive." };
        }
    }
}