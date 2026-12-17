using MediatR;
using SchoolCollege.Application.Repository;
using NewsletterEntity = SchoolCollege.Domain.Entities.Newsletter;
namespace SchoolCollege.Application.Features.Newsletter.Subscribe
{
    public class SubscribeNewsletterHandler : IRequestHandler<SubscribeNewsletterRequest, SubscribeNewsletterResponse>
    {
        private readonly INewsletterRepository _repository;
        public SubscribeNewsletterHandler(INewsletterRepository repository) => _repository = repository;
        public async Task<SubscribeNewsletterResponse> Handle(SubscribeNewsletterRequest request, CancellationToken cancellationToken)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var existing = await _repository.GetByEmailAsync(email);
            if (existing != null)
            {
                if (existing.IsSubscribed)
                    return new SubscribeNewsletterResponse { IsSuccess = false, Message = "This email is already subscribed." };
                existing.FullName = request.FullName?.Trim();
                existing.Source = request.Source?.Trim();
                existing.IsSubscribed = true;
                existing.IsActive = true;
                existing.SubscribedDate = DateTime.UtcNow;
                existing.UnsubscribedDate = null;
                existing.UnsubscribeToken = Guid.NewGuid();
                existing.ModifiedDate = DateTime.UtcNow;
                await _repository.UpdateAsync(existing);
                return new SubscribeNewsletterResponse { IsSuccess = true, Message = "Subscription reactivated successfully.", Id = existing.Id, UnsubscribeToken = existing.UnsubscribeToken };
            }
            var item = new NewsletterEntity { Email = email, FullName = request.FullName?.Trim(), Source = request.Source?.Trim(), IsSubscribed = true, SubscribedDate = DateTime.UtcNow, UnsubscribeToken = Guid.NewGuid(), CreatedDate = DateTime.UtcNow, IsActive = true };
            await _repository.AddAsync(item);
            return new SubscribeNewsletterResponse { IsSuccess = true, Message = "Subscribed successfully.", Id = item.Id, UnsubscribeToken = item.UnsubscribeToken };
        }
    }
}