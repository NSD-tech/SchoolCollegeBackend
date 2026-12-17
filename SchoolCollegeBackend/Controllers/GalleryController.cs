using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolCollege.Application.Features.Gallery.Create;
using SchoolCollege.Application.Features.Gallery.GetAll;
using SchoolCollege.Application.Features.Gallery.GetById;
using SchoolCollege.Application.Features.Gallery.Update;
using SchoolCollege.Application.Features.Gallery.Delete;
namespace SchoolCollegeBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GalleryController : ControllerBase
    {
        private readonly IMediator _mediator;
        public GalleryController(IMediator mediator) => _mediator = mediator;
        [HttpPost("CreateGallery")]
        public async Task<IActionResult> CreateGallery([FromBody] CreateGalleryRequest request) => Ok(await _mediator.Send(request));
        [HttpGet("GetAllGallery")]
        public async Task<IActionResult> GetAllGallery([FromQuery] GetAllGalleryRequest request) => Ok(await _mediator.Send(request));
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGalleryById(string id)
        {
            var response = await _mediator.Send(new GetGalleryByIdRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
        [HttpPut("UpdateGallery")]
        public async Task<IActionResult> UpdateGallery([FromBody] UpdateGalleryRequest request)
        {
            var response = await _mediator.Send(request);
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGallery(string id)
        {
            var response = await _mediator.Send(new DeleteGalleryRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
    }
}