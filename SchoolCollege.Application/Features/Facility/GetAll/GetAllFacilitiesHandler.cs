using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Facility.GetAll
{
    public class GetAllFacilitiesHandler : IRequestHandler<GetAllFacilitiesRequest, GetAllFacilitiesResponse>
    {
        private readonly IFacilityRepository _repository;
        public GetAllFacilitiesHandler(IFacilityRepository repository) => _repository = repository;
        public async Task<GetAllFacilitiesResponse> Handle(GetAllFacilitiesRequest request, CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.PageNumber);
            var size = Math.Clamp(request.PageSize, 1, 100);
            var (items, count) = await _repository.GetAllAsync(request.Search, request.FacilityType, request.IsActive, page, size);
            return new GetAllFacilitiesResponse { Data = items, TotalCount = count, PageNumber = page, PageSize = size, TotalPages = (int)Math.Ceiling(count / (double)size) };
        }
    }
}