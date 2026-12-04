using Microsoft.EntityFrameworkCore;
using WebBackendProject.Data;

namespace WebBackendProject.business.slides.services;

public class ViewSlideService
{
    private readonly ApplicationDbContext _context;

    public ViewSlideService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string?> ViewSlide(int id)
    {
        if ( id <= 0)
        {
            throw new ArgumentException("Invalid slide ID.", nameof(id));
        }

        return await _context.Slides
            .Where(f => f.Id == id)
            .Select(f => f.SlideLink)
            .FirstOrDefaultAsync();
    }
}