using Microsoft.EntityFrameworkCore;
using WebBackendProject.Data;

namespace WebBackendProject.business.slides.services;

public class DeleteSlideService
{
    private readonly ApplicationDbContext _context;

    public DeleteSlideService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> DeleteSlide(string id)
    {
        var existingSlide = await _context.Slides
            .FirstOrDefaultAsync(f => f.PublicId == id);

        if (existingSlide == null)
            return false;

        _context.Slides.Remove(existingSlide);

        await _context.SaveChangesAsync();

        return true;
    }
}