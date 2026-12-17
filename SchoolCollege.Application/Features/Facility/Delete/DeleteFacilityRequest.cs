using MediatR;
namespace SchoolCollege.Application.Features.Facility.Delete
{
    public class DeleteFacilityRequest : IRequest<DeleteFacilityResponse> { public string Id { get; set; } = string.Empty; }
}