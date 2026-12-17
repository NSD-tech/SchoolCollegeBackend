using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Facility.Update
{
    public class UpdateFacilityHandler : IRequestHandler<UpdateFacilityRequest, UpdateFacilityResponse>
    {
        private readonly IFacilityRepository _repository;
        public UpdateFacilityHandler(IFacilityRepository repository) => _repository = repository;
        public async Task<UpdateFacilityResponse> Handle(UpdateFacilityRequest request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetByIdAsync(request.Id);
            if (item == null) return new UpdateFacilityResponse { IsSuccess = false, Message = "Facility not found." };
            item.FacilityName = request.FacilityName.Trim(); item.Description = request.Description.Trim();
            item.FacilityType = request.FacilityType?.Trim(); item.ImagePath = request.ImagePath?.Trim();
            item.Location = request.Location?.Trim(); item.AvailabilityTime = request.AvailabilityTime?.Trim();
            item.DisplayOrder = request.DisplayOrder; item.IsActive = request.IsActive; item.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(item);
            return new UpdateFacilityResponse { IsSuccess = true, Message = "Facility updated successfully." };
        }
    }
}