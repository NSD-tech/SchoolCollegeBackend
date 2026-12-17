using MediatR;
namespace SchoolCollege.Application.Features.Facility.GetById
{
    public class GetFacilityByIdRequest : IRequest<GetFacilityByIdResponse> { public string Id { get; set; } = string.Empty; }
}