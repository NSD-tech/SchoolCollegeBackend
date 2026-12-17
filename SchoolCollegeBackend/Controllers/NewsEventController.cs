using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolCollege.Application.Features.NewsEvent.Create;
using SchoolCollege.Application.Features.NewsEvent.GetAll;
using SchoolCollege.Application.Features.NewsEvent.GetById;
using SchoolCollege.Application.Features.NewsEvent.Update;
using SchoolCollege.Application.Features.NewsEvent.Delete;
namespace SchoolCollegeBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsEventController : ControllerBase
    {
        private readonly IMediator _mediator;
        public NewsEventController(IMediator mediator) => _mediator = mediator;
        [HttpPost("CreateNewsEvent")]
        public async Task<IActionResult> Create([FromBody] CreateNewsEventRequest request)
        {
            try { return Ok(await _mediator.Send(request)); }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        }
        [HttpGet("GetAllNewsEvents")]
        public async Task<IActionResult> GetAll([FromQuery] GetAllNewsEventsRequest request) => Ok(await _mediator.Send(request));
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var response = await _mediator.Send(new GetNewsEventByIdRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
        [HttpPut("UpdateNewsEvent")]
        public async Task<IActionResult> Update([FromBody] UpdateNewsEventRequest request)
        {
            var response = await _mediator.Send(request);
            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var response = await _mediator.Send(new DeleteNewsEventRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
    }
}