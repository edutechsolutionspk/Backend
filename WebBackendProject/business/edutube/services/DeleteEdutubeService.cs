using Microsoft.EntityFrameworkCore;
using WebBackendProject.Data;

namespace WebBackendProject.business.edutube.services
{
    public class DeleteEdutubeService
    {
        private ApplicationDbContext _context;
        public DeleteEdutubeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> DeleteEdutube(int? schoolId, int? edutubeId)
        {
            var query = _context.Edutube.AsQueryable();

            query = schoolId.HasValue
                ? query.Where(s => s.school_id == schoolId.Value)
                : query.Where(s => s.id == edutubeId!.Value);

            var deletedRows = await query.ExecuteDeleteAsync();

            return deletedRows > 0;
        }
    }
}
