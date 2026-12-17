using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.HeroSlide.GetAll
{
    public class GetAllHeroSlidesHandler : IRequestHandler<GetAllHeroSlidesRequest, GetAllHeroSlidesResponse>
    {
        private readonly IHeroSlideRepository _repository;
        public GetAllHeroSlidesHandler(IHeroSlideRepository repository) => _repository = repository;
        public async Task<GetAllHeroSlidesResponse> Handle(GetAllHeroSlidesRequest request, CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.PageNumber);
            var size = Math.Clamp(request.PageSize, 1, 100);
            var (items, count) = await _repository.GetAllAsync(request.Search, request.IsActiveSlide, request.IsActive, page, size);
            return new GetAllHeroSlidesResponse { Data = items, TotalCount = count, PageNumber = page, PageSize = size, TotalPages = (int)Math.Ceiling(count / (double)size) };
        }
    }
}