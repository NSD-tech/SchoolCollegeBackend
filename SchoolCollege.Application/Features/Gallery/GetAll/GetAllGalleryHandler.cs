using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Gallery.GetAll
{
    public class GetAllGalleryHandler : IRequestHandler<GetAllGalleryRequest, GetAllGalleryResponse>
    {
        private readonly IGalleryRepository _repository;
        public GetAllGalleryHandler(IGalleryRepository repository) => _repository = repository;
        public async Task<GetAllGalleryResponse> Handle(GetAllGalleryRequest request, CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.PageNumber);
            var size = Math.Clamp(request.PageSize, 1, 100);
            var (items, count) = await _repository.GetAllAsync(request.Search, request.Category, request.MediaType, request.IsFeatured, request.IsActive, page, size);
            return new GetAllGalleryResponse { Data = items, TotalCount = count, PageNumber = page, PageSize = size, TotalPages = (int)Math.Ceiling(count / (double)size) };
        }
    }
}