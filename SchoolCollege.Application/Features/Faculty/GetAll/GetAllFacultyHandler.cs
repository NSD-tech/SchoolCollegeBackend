using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Faculty.GetAll
{
    public class GetAllFacultyHandler : IRequestHandler<GetAllFacultyRequest, GetAllFacultyResponse>
    {
        private readonly IFacultyRepository _repository;
        public GetAllFacultyHandler(IFacultyRepository repository) => _repository = repository;

        public async Task<GetAllFacultyResponse> Handle(GetAllFacultyRequest request, CancellationToken cancellationToken)
        {
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);
            var (faculties, totalCount) = await _repository.GetAllAsync(
                request.Search, request.Department, request.Designation, request.IsActive, pageNumber, pageSize);
            return new GetAllFacultyResponse
            {
                Data = faculties, TotalCount = totalCount, PageNumber = pageNumber,
                PageSize = pageSize, TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }
    }
}