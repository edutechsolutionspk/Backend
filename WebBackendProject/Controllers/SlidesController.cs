using Microsoft.AspNetCore.Mvc;
using WebBackendProject.business.slides.dto;
using WebBackendProject.business.slides.services;

namespace WebBackendProject.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SlidesController : ControllerBase
{
    private readonly PostSlideService _postSlideService;
    private readonly GetSlidesService _getSlidesService;
    private readonly ViewSlideService _viewSlideService;
    private readonly DeleteSlideService _deleteSlideService;

    public SlidesController(
        PostSlideService postSlideService,
        GetSlidesService getSlidesService,
        ViewSlideService viewSlideService,
        DeleteSlideService deleteSlideService)
    {
        _postSlideService = postSlideService;
        _getSlidesService = getSlidesService;
        _viewSlideService = viewSlideService;
        _deleteSlideService = deleteSlideService;
    }

    [HttpPost("PostSlide")]
    public async Task<IActionResult> PostSlideLink(
        [FromBody] SlidesCreateDto request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.link))
            {
                return BadRequest(new
                {
                    message = "No link provided."
                });
            }

            await _postSlideService.PostSlide(request);

            return Ok(new
            {
                message = "File uploaded successfully."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Internal server error: " + ex.Message
            });
        }
    }

    [HttpPost("GetSlides")]
    public async Task<IActionResult> GetAllSlide(
        [FromBody] GetSlidesDto dto)
    {
        try
        {
            var slides = await _getSlidesService.GetSlides(dto);

            return Ok(new
            {
                success = true,
                allfiles = slides
            });
        }
        catch (Exception ex)
        {

            return StatusCode(500, new
            {
                message = "Internal server error: " + ex.Message
            });
        }
    }

    [HttpGet("ViewSlides")]
    public async Task<IActionResult> ViewSlide([FromQuery] int id)
    {
        try
        {
            var slideLink = await _viewSlideService.ViewSlide(id);

            return Ok(new
            {
                success = true,
                slide = slideLink == null
                    ? null
                    : new { SlideLink = slideLink }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Internal server error: " + ex.Message
            });
        }
    }

    [HttpDelete("DeleteSlide")]
    public async Task<IActionResult> DeleteSlide(
        [FromQuery] string id)
    {
        try
        {
            bool deleted = await _deleteSlideService.DeleteSlide(id);

            if (!deleted)
            {
                return BadRequest(new
                {
                    message = "The requested link was not found."
                });
            }

            return Ok(new
            {
                message = "Slide deleted successfully!"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while deleting the file.",
                error = ex.Message
            });
        }
    }
}