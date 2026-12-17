using SchoolCollege.Domain.Entities;

namespace SchoolCollege.Application.Services
{
    public interface ITokenService
    {
        (string AccessToken, DateTime ExpiresAtUtc) CreateAccessToken(User user);
    }
}
