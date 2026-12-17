using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.NewsEvent.Update
{
    public class UpdateNewsEventHandler : IRequestHandler<UpdateNewsEventRequest, UpdateNewsEventResponse>
    {
        private readonly INewsEventRepository _repository;
        public UpdateNewsEventHandler(INewsEventRepository repository) => _repository = repository;
        public async Task<UpdateNewsEventResponse> Handle(UpdateNewsEventRequest request, CancellationToken cancellationToken)
        {
            if (request.EndDate.HasValue && request.EndDate < request.EventDate)
                return new UpdateNewsEventResponse { IsSuccess = false, Message = "EndDate must be on or after EventDate." };
            var item = await _repository.GetByIdAsync(request.Id);
            if (item == null) return new UpdateNewsEventResponse { IsSuccess = false, Message = "News/Event not found." };
            item.Title = request.Title.Trim(); item.Description = request.Description.Trim();
            item.Category = request.Category?.Trim(); item.ImagePath = request.ImagePath?.Trim();
            item.EventDate = request.EventDate; item.EndDate = request.EndDate;
            item.Venue = request.Venue?.Trim(); item.OrganizedBy = request.OrganizedBy?.Trim();
            item.IsPublished = request.IsPublished; item.IsFeatured = request.IsFeatured;
            item.IsActive = request.IsActive; item.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(item);
            return new UpdateNewsEventResponse { IsSuccess = true, Message = "News/Event updated successfully." };
        }
    }
}