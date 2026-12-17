using MediatR;
using SchoolCollege.Application.Repository;
using SchoolCollege.Application.Services;

namespace SchoolCollege.Application.Features.User.Login
{
    public class LoginHandler : IRequestHandler<LoginRequest, LoginResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public LoginHandler(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public async Task<LoginResponse> Handle(LoginRequest request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return new LoginResponse { IsSuccess = false, Message = "Invalid email or password." };

            if (!user.IsActive)
                return new LoginResponse { IsSuccess = false, Message = "Your account is inactive." };

            var token = _tokenService.CreateAccessToken(user);
            return new LoginResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Mobile = user.Mobile,
                Role = user.Role,
                AccessToken = token.AccessToken,
                TokenType = "Bearer",
                ExpiresAtUtc = token.ExpiresAtUtc,
                IsSuccess = true,
                Message = "Login successful."
            };
        }
    }
}
