using MediatR;
using SchoolCollege.Application.Repository;
using UserEntity = SchoolCollege.Domain.Entities.User;
namespace SchoolCollege.Application.Features.User.Create
{
    public class CreateUserHandler : IRequestHandler<CreateUserRequest, CreateUserResponse>
    {
        private readonly IUserRepository _userRepository;

        public CreateUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<CreateUserResponse> Handle(
            CreateUserRequest request,
            CancellationToken cancellationToken)
        {
            var existingUser = await _userRepository.GetByEmailAsync(request.Email);

            if (existingUser != null)
            {
                return new CreateUserResponse
                {
                    IsSuccess = false,
                    Message = "Email already exists."
                };
            }

            var user = new UserEntity
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Mobile = request.Mobile,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = string.IsNullOrWhiteSpace(request.Role)
                    ? "Student"
                    : request.Role,
                Address = request.Address,
                City = request.City,
                State = request.State,
                Country = request.Country,
                PostalCode = request.PostalCode,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            await _userRepository.AddAsync(user);

            return new CreateUserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Mobile = user.Mobile,
                Role = user.Role,
                IsSuccess = true,
                Message = "User created successfully."
            };
        }
    }
}