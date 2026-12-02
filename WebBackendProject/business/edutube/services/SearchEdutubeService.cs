using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBackendProject.business.edutube.dtos;
using WebBackendProject.Data;
using WebBackendProject.Models;
using WebBackendProject.Services;

namespace WebBackendProject.business.edutube.services
{
    public class SearchEdutubeService
    {
        private ApplicationDbContext _context;
        private ClassesSubjectsServices _classesSubjectsServices;
        public SearchEdutubeService(ApplicationDbContext context)
        {
            _context = context;
            _classesSubjectsServices = new ClassesSubjectsServices(context);
        }

        public async Task<EdutechSearchResponse?> SearchVideos([FromBody] EdutubeSearchDto model, [FromQuery] string? searchQuery = null, int page = 1)
        {
            string? category = model.category;

            if (string.IsNullOrEmpty(category))
            {
                int? classIdResult = await _classesSubjectsServices.GetStudentClassId(model.userid);
                if (classIdResult.HasValue) // Check if user exists
                {
                    category = GetCategory(classIdResult.Value);
                }
            }

            IQueryable<Models.edutube> query = _context.Edutube.Where(v => v.school_id == model.schoolid);

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(v => v.category == category);
            }

            if (!string.IsNullOrEmpty(searchQuery))
            {
                query = query.Where(v => v.title.ToLower().Contains(searchQuery.ToLower()));
            }

            var totalRecords = await query.CountAsync(); ;
            int pageSize = 15;
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            if (totalPages == 0)
                totalPages = 1;

            int currentPage = page;

            if (currentPage < 1)
                currentPage = totalPages;
            else if (currentPage > totalPages)
                currentPage = 1;

            var videos = await query
                .OrderBy(s => s.id)
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize).Select(v => new EdutubeSearch
                {
                    id = v.id,
                    title = v.title,
                    link = v.link
                }
                ).ToListAsync();

            return new EdutechSearchResponse
            {
                success = true,
                videos = videos ?? [],
                totalPages = totalPages,
                currentPage = currentPage
            };
        }

        private string GetCategory(int classId)
        {
            if (classId >= 1 && classId <= 3)
                return "Pre-Elementary";
            else if (classId >= 4 && classId <= 11)
                return "Elementary";
            else if (classId >= 12 && classId <= 13)
                return "Secondary";

            return "Unknown";
        }

    }
}
