using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.NewsEvent.GetAll
{
    public class GetAllNewsEventsHandler : IRequestHandler<GetAllNewsEventsRequest, GetAllNewsEventsResponse>
    {
        private readonly INewsEventRepository _repository;
        public GetAllNewsEventsHandler(INewsEventRepository repository) => _repository = repository;
        public async Task<GetAllNewsEventsResponse> Handle(GetAllNewsEventsRequest request, CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.PageNumber);
            var size = Math.Clamp(request.PageSize, 1, 100);
            var (items, count) = await _repository.GetAllAsync(request.Search, request.Category, request.IsPublished, request.IsFeatured, request.IsActive, page, size);
            return new GetAllNewsEventsResponse { Data = items, TotalCount = count, PageNumber = page, PageSize = size, TotalPages = (int)Math.Ceiling(count / (double)size) };
        }
    }
}