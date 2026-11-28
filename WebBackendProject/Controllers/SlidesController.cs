using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NanoidDotNet;
using WebBackendProject.Data;
using WebBackendProject.Models;

namespace WebBackendProject.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SlidesController : ControllerBase
{
	public class SlidesCreateDto
	{
		public int classId { get; set; }

		public string link { get; set; }

		public string fileName { get; set; }

		public int subjectId { get; set; }

		public int schoolId { get; set; }
	}

	public class GetSlidesDto
	{
		public int classId { get; set; }

		public int subjectId { get; set; }

		public int? schoolid { get; set; }

		public int? userid { get; set; }
	}

	private ApplicationDbContext _context;

	public SlidesController(ApplicationDbContext context)
	{
		_context = context;
	}

	[HttpPost("PostSlide")]
	public async Task<IActionResult> PostSlideLink([FromBody] SlidesCreateDto request)
	{
		if (request.link == null)
		{
			return BadRequest(new
			{
				message = "No link provided."
			});
		}
		try
		{
			slides slides2 = new slides
			{
				Name = request.fileName,
				SlideLink = request.link,
				ClassId = request.classId,
				SubjectId = request.subjectId,
				schoolId = request.schoolId
			};
			slides slides3 = slides2;
			slides3.PublicId = await Nanoid.GenerateAsync();
			slides2.UploadDate = DateTime.UtcNow;
			await _context.Slides.AddAsync(slides2);
			await _context.SaveChangesAsync();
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
	public async Task<IActionResult> GetAllSlide([FromBody] GetSlidesDto dto)
	{
		try
		{
			int schoolid;
			if (!dto.schoolid.HasValue)
			{
				schoolid = await (from s in _context.Teachers
					where (int?)s.id == dto.userid
					select s.school_id).FirstOrDefaultAsync();
			}
			else
			{
				schoolid = dto.schoolid.Value;
			}
			var query = from f in _context.Slides
				where f.schoolId == schoolid && f.SubjectId == dto.subjectId && dto.classId == f.ClassId
				select new
				{
					Id = f.Id,
					FileName = f.Name
				};
			return Ok(new
			{
				success = true,
				allfiles = query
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
			return Ok(new
			{
				success = true,
				slide = await (from f in _context.Slides
					where f.Id == id
					select new { f.SlideLink }).FirstOrDefaultAsync()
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
	public async Task<IActionResult> DeleteSlide([FromQuery] string id)
	{
		try
		{
			slides existingFile = await _context.Slides.FirstOrDefaultAsync((slides f) => f.PublicId == id);
			if (existingFile == null)
			{
				return BadRequest(new
				{
					message = "The requested link was not found."
				});
			}
			_context.Slides.Remove(existingFile);
			await _context.SaveChangesAsync();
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
