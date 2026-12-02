using WebBackendProject.business.edutube.dtos;
using WebBackendProject.Data;
using WebBackendProject.Models;

namespace WebBackendProject.business.edutube.services
{
    public class UploadEdutechService
    { 
        private  ApplicationDbContext _context;
        public UploadEdutechService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> UploadVideoAsync(UploadEdutubeRequest video)
        {
            ArgumentNullException.ThrowIfNull(video);

            bool isAdmin = video.isAdmin;

            var newvideo = new Models.edutube
            {
                title = video.title,
                link = video.link,
                category = video.category,
                upload_date = DateTime.Now,
                school_id = video.school_id,
                added_by_master = isAdmin ? video.added_by : null,
                added_by_school = isAdmin ? null : video.added_by
            };

            _context.Edutube.Add(newvideo);
            await _context.SaveChangesAsync();
            return 0;
        }
    }
}
