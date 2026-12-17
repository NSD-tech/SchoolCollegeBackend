using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.User.Update
{
    public class UpdateUserHandler
        : IRequestHandler<UpdateUserRequest, UpdateUserResponse>
    {
        private readonly IUserRepository _userRepository;

        public UpdateUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UpdateUserResponse> Handle(
            UpdateUserRequest request,
            CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);

            if (user == null)
            {
                return new UpdateUserResponse
                {
                    IsSuccess = false,
                    Message = "User not found."
                };
            }

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.Mobile = request.Mobile;
            user.Role = request.Role ?? user.Role;
            user.Address = request.Address;
            user.City = request.City;
            user.State = request.State;
            user.Country = request.Country;
            user.PostalCode = request.PostalCode;
            user.DateOfBirth = request.DateOfBirth;
            user.Gender = request.Gender;
            user.ModifiedDate = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            return new UpdateUserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Mobile = user.Mobile,
                IsSuccess = true,
                Message = "User updated successfully."
            };
        }
    }
}