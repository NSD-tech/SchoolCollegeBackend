using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Facility.GetById
{
    public class GetFacilityByIdHandler : IRequestHandler<GetFacilityByIdRequest, GetFacilityByIdResponse>
    {
        private readonly IFacilityRepository _repository;
        public GetFacilityByIdHandler(IFacilityRepository repository) => _repository = repository;
        public async Task<GetFacilityByIdResponse> Handle(GetFacilityByIdRequest request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetByIdAsync(request.Id);
            return item == null
                ? new GetFacilityByIdResponse { IsSuccess = false, Message = "Facility not found." }
                : new GetFacilityByIdResponse { IsSuccess = true, Message = "Facility retrieved successfully.", Data = item };
        }
    }
}