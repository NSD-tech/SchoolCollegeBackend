using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Gallery.GetById
{
    public class GetGalleryByIdHandler : IRequestHandler<GetGalleryByIdRequest, GetGalleryByIdResponse>
    {
        private readonly IGalleryRepository _repository;
        public GetGalleryByIdHandler(IGalleryRepository repository) => _repository = repository;
        public async Task<GetGalleryByIdResponse> Handle(GetGalleryByIdRequest request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetByIdAsync(request.Id);
            return item == null
                ? new GetGalleryByIdResponse { IsSuccess = false, Message = "Gallery item not found." }
                : new GetGalleryByIdResponse { IsSuccess = true, Message = "Gallery item retrieved successfully.", Data = item };
        }
    }
}