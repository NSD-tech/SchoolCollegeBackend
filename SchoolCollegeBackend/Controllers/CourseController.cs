using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolCollege.Application.Features.Course.Create;
using SchoolCollege.Application.Features.Course.GetAll;
using SchoolCollege.Application.Features.Course.GetById;
using SchoolCollege.Application.Features.Course.Update;
using SchoolCollege.Application.Features.Course.Delete;

namespace SchoolCollegeBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CourseController(IMediator mediator) => _mediator = mediator;

        [HttpPost("CreateCourse")]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpGet("GetAllCourses")]
        public async Task<IActionResult> GetAllCourses([FromQuery] GetAllCoursesRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(string id)
        {
            var response = await _mediator.Send(new GetCourseByIdRequest { Id = id });
            if (!response.IsSuccess) return NotFound(response);
            return Ok(response);
        }

        [HttpPut("UpdateCourse")]
        public async Task<IActionResult> UpdateCourse([FromBody] UpdateCourseRequest request)
        {
            var response = await _mediator.Send(request);
            if (!response.IsSuccess) return NotFound(response);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(string id)
        {
            var response = await _mediator.Send(new DeleteCourseRequest { Id = id });
            if (!response.IsSuccess) return NotFound(response);
            return Ok(response);
        }
    }
}