using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolCollege.Application.Features.Faculty.Create;
using SchoolCollege.Application.Features.Faculty.GetAll;
using SchoolCollege.Application.Features.Faculty.GetById;
using SchoolCollege.Application.Features.Faculty.Update;
using SchoolCollege.Application.Features.Faculty.Delete;

namespace SchoolCollegeBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacultyController : ControllerBase
    {
        private readonly IMediator _mediator;
        public FacultyController(IMediator mediator) => _mediator = mediator;

        [HttpPost("CreateFaculty")]
        public async Task<IActionResult> CreateFaculty([FromBody] CreateFacultyRequest request)
            => Ok(await _mediator.Send(request));

        [HttpGet("GetAllFaculty")]
        public async Task<IActionResult> GetAllFaculty([FromQuery] GetAllFacultyRequest request)
            => Ok(await _mediator.Send(request));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFacultyById(string id)
        {
            var response = await _mediator.Send(new GetFacultyByIdRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }

        [HttpPut("UpdateFaculty")]
        public async Task<IActionResult> UpdateFaculty([FromBody] UpdateFacultyRequest request)
        {
            var response = await _mediator.Send(request);
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFaculty(string id)
        {
            var response = await _mediator.Send(new DeleteFacultyRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
    }
}