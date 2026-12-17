using NewsEventEntity = SchoolCollege.Domain.Entities.NewsEvent;
namespace SchoolCollege.Application.Features.NewsEvent.GetById
{
    public class GetNewsEventByIdResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public NewsEventEntity? Data { get; set; }
    }
}