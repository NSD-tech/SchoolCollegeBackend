using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolCollege.Application.Features.Newsletter.Subscribe;
using SchoolCollege.Application.Features.Newsletter.GetAll;
using SchoolCollege.Application.Features.Newsletter.GetById;
using SchoolCollege.Application.Features.Newsletter.Unsubscribe;
using SchoolCollege.Application.Features.Newsletter.Delete;
namespace SchoolCollegeBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsletterController : ControllerBase
    {
        private readonly IMediator _mediator;
        public NewsletterController(IMediator mediator) => _mediator = mediator;

        [HttpPost("Subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] SubscribeNewsletterRequest request)
        {
            var response = await _mediator.Send(request);
            return response.IsSuccess ? Ok(response) : Conflict(response);
        }

        [HttpGet("GetAllNewsletters")]
        public async Task<IActionResult> GetAllNewsletters([FromQuery] GetAllNewslettersRequest request)
            => Ok(await _mediator.Send(request));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var response = await _mediator.Send(new GetNewsletterByIdRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }

        [HttpGet("Unsubscribe/{token:guid}")]
        public async Task<IActionResult> Unsubscribe(Guid token)
        {
            var response = await _mediator.Send(new UnsubscribeNewsletterRequest { Token = token });
            return response.IsSuccess ? Ok(response) : BadRequest(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var response = await _mediator.Send(new DeleteNewsletterRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
    }
}