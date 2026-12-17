using SchoolCollege.Domain.Entities;
namespace SchoolCollege.Application.Features.Facility.GetAll
{
    public class GetAllFacilitiesResponse
    {
        public List<Facility> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}