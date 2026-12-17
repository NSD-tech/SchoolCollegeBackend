using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Facility.Delete
{
    public class DeleteFacilityHandler : IRequestHandler<DeleteFacilityRequest, DeleteFacilityResponse>
    {
        private readonly IFacilityRepository _repository;
        public DeleteFacilityHandler(IFacilityRepository repository) => _repository = repository;
        public async Task<DeleteFacilityResponse> Handle(DeleteFacilityRequest request, CancellationToken cancellationToken)
        {
            var deleted = await _repository.DeleteAsync(request.Id);
            return deleted
                ? new DeleteFacilityResponse { IsSuccess = true, Message = "Facility deactivated successfully." }
                : new DeleteFacilityResponse { IsSuccess = false, Message = "Facility not found or already inactive." };
        }
    }
}