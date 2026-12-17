using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolCollege.Application.Features.User.Create;
using SchoolCollege.Application.Features.User.Login;
using SchoolCollege.Application.Features.User.GetById;
using SchoolCollege.Application.Features.User.Update;
using SchoolCollege.Application.Features.User.Delete;
using SchoolCollege.Application.Features.User.GetAll;
namespace SchoolCollegeBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser(
            [FromBody] CreateUserRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(
          [FromBody] LoginRequest request,
          CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);

            if (!result.IsSuccess)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(
    string id,
    CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetUserByIdRequest { Id = id },
                cancellationToken);

            if (result == null)
            {
                return NotFound(new
                {
                    IsSuccess = false,
                    Message = "User not found."
                });
            }

            return Ok(result);
        }
        [HttpPut("UpdateUser")]
        public async Task<IActionResult> UpdateUser(
         [FromBody] UpdateUserRequest request,
          CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(
        string id,
        CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new DeleteUserRequest { Id = id },
                cancellationToken);

            if (!result.IsSuccess)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers(
           [FromQuery] GetAllUsersRequest request,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);

            return Ok(result);
        }
    }
}