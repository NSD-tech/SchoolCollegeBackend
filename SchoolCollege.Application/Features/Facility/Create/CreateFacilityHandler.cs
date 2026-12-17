using MediatR;
using SchoolCollege.Application.Repository;
using FacilityEntity = SchoolCollege.Domain.Entities.Facility;
namespace SchoolCollege.Application.Features.Facility.Create
{
    public class CreateFacilityHandler : IRequestHandler<CreateFacilityRequest, CreateFacilityResponse>
    {
        private readonly IFacilityRepository _repository;
        public CreateFacilityHandler(IFacilityRepository repository) => _repository = repository;
        public async Task<CreateFacilityResponse> Handle(CreateFacilityRequest request, CancellationToken cancellationToken)
        {
            var item = new FacilityEntity {
                FacilityName = request.FacilityName.Trim(), Description = request.Description.Trim(),
                FacilityType = request.FacilityType?.Trim(), ImagePath = request.ImagePath?.Trim(),
                Location = request.Location?.Trim(), AvailabilityTime = request.AvailabilityTime?.Trim(),
                DisplayOrder = request.DisplayOrder, CreatedDate = DateTime.UtcNow, IsActive = true
            };
            await _repository.AddAsync(item);
            return new CreateFacilityResponse { Id = item.Id, FacilityName = item.FacilityName, Message = "Facility created successfully." };
        }
    }
}