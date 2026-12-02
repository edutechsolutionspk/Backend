using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBackendProject.business.edutube.dtos;
using WebBackendProject.business.edutube.services;
using WebBackendProject.Data;
using WebBackendProject.Models;
using WebBackendProject.Services;

namespace WebBackendProject.Controllers
{
    [Route("api/EdutubeController")]
    public class EdutubeController : ControllerBase
    {

        ApplicationDbContext _context;
        UploadEdutechService _uploadEdutechService;
        SearchEdutubeService _searchEdutubeService;
        DeleteEdutubeService _deleteEdutubeService;
        public EdutubeController(ApplicationDbContext context)
        {
            _context = context;
            _uploadEdutechService = new UploadEdutechService(_context);
            _searchEdutubeService = new SearchEdutubeService(_context);
            _deleteEdutubeService = new DeleteEdutubeService(_context);
        }

        [HttpPost("UploadEdutubeVideo")]
        public async Task<IActionResult> UploadVideo([FromBody] UploadEdutubeRequest video)
        {
            try
            {
                await _uploadEdutechService.UploadVideoAsync(video);
                return Ok(new { message = "Video uploaded successfully." });
            }
            catch (Exception ex)
            {
                if (ex is ArgumentNullException dbEx)
                {
                    return BadRequest("Video object is null.");
                }

                string inner = ex.InnerException != null ? ex.InnerException.Message : "No inner exception";

                return StatusCode(500, new
                {
                    error = "An unexpected error occurred.",
                    message = ex.Message,
                    innerException = inner
                });
            }
        }


        [HttpPost("SearchVideos")]
        public async Task<IActionResult> SearchVideos([FromBody] EdutubeSearchDto Model, [FromQuery] string? searchQuery = null, int page = 1)
        {
            try
            {
                var videos = await _searchEdutubeService.SearchVideos(Model, searchQuery, page);
                return Ok(videos);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Server error", error = ex.Message });
            }
        }

        [HttpDelete("DeleteVideo")]
        public async Task<IActionResult> DeleteVideo([FromQuery] int id)
        {
            try
            {
                await _deleteEdutubeService.DeleteEdutube(null, id);

                return Ok(new { message = "Video deleted successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the video.", error = ex.Message });
            }
        }

    }
}


