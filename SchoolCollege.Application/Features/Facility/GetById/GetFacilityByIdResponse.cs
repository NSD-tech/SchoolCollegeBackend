using SchoolCollege.Domain.Entities;
namespace SchoolCollege.Application.Features.Facility.GetById
{
    public class GetFacilityByIdResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public Facility? Data { get; set; }
    }
}