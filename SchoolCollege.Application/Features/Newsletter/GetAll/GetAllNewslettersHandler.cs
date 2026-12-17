using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Newsletter.GetAll
{
    public class GetAllNewslettersHandler : IRequestHandler<GetAllNewslettersRequest, GetAllNewslettersResponse>
    {
        private readonly INewsletterRepository _repository;
        public GetAllNewslettersHandler(INewsletterRepository repository) => _repository = repository;
        public async Task<GetAllNewslettersResponse> Handle(GetAllNewslettersRequest request, CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.PageNumber);
            var size = Math.Clamp(request.PageSize, 1, 100);
            var (items, count) = await _repository.GetAllAsync(request.Search, request.IsSubscribed, page, size);
            return new GetAllNewslettersResponse { Data = items, TotalCount = count, PageNumber = page, PageSize = size, TotalPages = (int)Math.Ceiling(count / (double)size) };
        }
    }
}