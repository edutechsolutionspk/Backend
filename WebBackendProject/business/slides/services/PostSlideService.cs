using NanoidDotNet;
using WebBackendProject.Data;
using WebBackendProject.business.slides.dto;

namespace WebBackendProject.business.slides.services;

public class PostSlideService
{
    private readonly ApplicationDbContext _context;

    public PostSlideService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> PostSlide(SlidesCreateDto request)
    {
        if (string.IsNullOrWhiteSpace(request.link))
            return false;

        var slide = new Models.slides
        {
            Name = request.fileName,
            SlideLink = request.link,
            ClassId = request.classId,
            SubjectId = request.subjectId,
            schoolId = request.schoolId,
            PublicId = await Nanoid.GenerateAsync(),
            UploadDate = DateTime.UtcNow
        };

        await _context.Slides.AddAsync(slide);
        await _context.SaveChangesAsync();

        return true;
    }
}