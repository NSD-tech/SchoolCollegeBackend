using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolCollege.Application.Features.HeroSlide.Create;
using SchoolCollege.Application.Features.HeroSlide.GetAll;
using SchoolCollege.Application.Features.HeroSlide.GetById;
using SchoolCollege.Application.Features.HeroSlide.Update;
using SchoolCollege.Application.Features.HeroSlide.Delete;
namespace SchoolCollegeBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HeroSlideController : ControllerBase
    {
        private readonly IMediator _mediator;
        public HeroSlideController(IMediator mediator) => _mediator = mediator;
        [HttpPost("CreateHeroSlide")]
        public async Task<IActionResult> CreateHeroSlide([FromBody] CreateHeroSlideRequest request) => Ok(await _mediator.Send(request));
        [HttpGet("GetAllHeroSlides")]
        public async Task<IActionResult> GetAllHeroSlides([FromQuery] GetAllHeroSlidesRequest request) => Ok(await _mediator.Send(request));
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHeroSlideById(string id)
        {
            var response = await _mediator.Send(new GetHeroSlideByIdRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
        [HttpPut("UpdateHeroSlide")]
        public async Task<IActionResult> UpdateHeroSlide([FromBody] UpdateHeroSlideRequest request)
        {
            var response = await _mediator.Send(request);
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHeroSlide(string id)
        {
            var response = await _mediator.Send(new DeleteHeroSlideRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
    }
}