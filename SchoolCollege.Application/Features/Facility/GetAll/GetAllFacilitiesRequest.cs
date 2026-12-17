using MediatR;
namespace SchoolCollege.Application.Features.Facility.GetAll
{
    public class GetAllFacilitiesRequest : IRequest<GetAllFacilitiesResponse>
    {
        public string? Search { get; set; }
        public string? FacilityType { get; set; }
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}