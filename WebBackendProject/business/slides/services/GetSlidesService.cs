using Microsoft.EntityFrameworkCore;
using WebBackendProject.Data;
using WebBackendProject.business.slides.dto;

namespace WebBackendProject.business.slides.services;

public class GetSlidesService
{
    private readonly ApplicationDbContext _context;

    public GetSlidesService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<SlidesResponseDto>> GetSlides(GetSlidesDto dto)
    {
        int schoolId;

        if (!dto.schoolid.HasValue)
        {
            schoolId = await _context.Teachers
                .Where(t => t.id == dto.userid)
                .Select(t => t.school_id)
                .FirstOrDefaultAsync();
        }
        else
        {
            schoolId = dto.schoolid.Value;
        }

        return await _context.Slides
            .Where(f =>
                f.schoolId == schoolId &&
                f.SubjectId == dto.subjectId &&
                f.ClassId == dto.classId)
            .Select(f => new SlidesResponseDto
            {
                Id = f.Id,
                FileName = f.Name
            })
            .ToListAsync();
    }
}