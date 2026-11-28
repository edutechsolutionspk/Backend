using Microsoft.EntityFrameworkCore;
using WebBackendProject.business.assessment.dtos;
using WebBackendProject.Data;
using WebBackendProject.Models;
using WebBackendProject.Other;

namespace WebBackendProject.business.assessment.services;

public class AssessmentFolderService
{
    private const string Module = "assessment";

    private readonly ApplicationDbContext _context;
    private readonly FolderAndFilesHandler _handler;

    public AssessmentFolderService(ApplicationDbContext context)
    {
        _context = context;
        _handler = new FolderAndFilesHandler(context);
    }

    public async Task<CreateAssessmentFolderResponse> CreateFolder(AssessmentFolderDto request)
    {
        if (string.IsNullOrWhiteSpace(request.folder_name) ||
            request.school_id <= 0 || request.class_id <= 0 || request.subject_id <= 0)
        {
            return new CreateAssessmentFolderResponse(400, "Invalid input data.", 0);
        }

        if (!IsValidFolderName(request.folder_name))
        {
            return new CreateAssessmentFolderResponse(400, "Folder name contains invalid characters.", 0);
        }

        if (await _context.Folders.AnyAsync(f =>
                f.folder_name == request.folder_name &&
                f.school_id == request.school_id &&
                f.class_id == request.class_id &&
                f.subject_id == request.subject_id &&
                f.module == Module))
        {
            return new CreateAssessmentFolderResponse(400, "A folder with the same name already exists.", 0);
        }

        string? folderPath = _handler.CreateFolder(
            request.class_id, request.subject_id, Module, request.folder_name, null, request.school_id);

        if (string.IsNullOrEmpty(folderPath))
        {
            return new CreateAssessmentFolderResponse(400, "School, class or subject was not found.", 0);
        }
        folders folder = new folders
        {
            folder_name = request.folder_name,
            folder_path = folderPath,
            subject_id = request.subject_id,
            class_id = request.class_id,
            module = Module,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow,
            school_id = request.school_id,
            created_by = request.master_id
        };
        _context.Folders.Add(folder);

        try
        { 
            await _context.SaveChangesAsync();
        } catch (DbUpdateException ex)
        {
            throw new Exception(ex.GetBaseException().Message);
        }
         
        return new CreateAssessmentFolderResponse(200, "Folder created successfully!", folder.id);
    }

    public async Task<List<AssessmentFolderItem>> GetFolders(AssessmentFolderRequest request)
    {
        return await _context.Folders
            .AsNoTracking()
            .Where(f => f.school_id == request.schoolId &&
                        f.class_id == request.classId &&
                        f.subject_id == request.subjectId &&
                        f.module == Module)
            .OrderBy(f => f.id)
            .Select(f => new AssessmentFolderItem { id = f.id, name = f.folder_name })
            .ToListAsync();
    }

    public async Task<DeleteAssessmentFileResponse> DeleteFolder(int folderId)
    {
        var folder = await _context.Folders
            .FirstOrDefaultAsync(f => f.id == folderId && f.module == Module);

        if (folder == null)
        {
            return new DeleteAssessmentFileResponse(404, "Folder not found.");
        }

        var files = await _context.assessmentFiles
            .Where(f => f.folder_id == folderId)
            .ToListAsync();

        foreach (var file in files)
        {
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", file.file_path);
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }

        _context.assessmentFiles.RemoveRange(files);
        await _context.SaveChangesAsync();

        string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folder.folder_path);
        if (Directory.Exists(folderPath))
        {
            Directory.Delete(folderPath, true);
        }

        _context.Folders.Remove(folder);
        await _context.SaveChangesAsync();

        return new DeleteAssessmentFileResponse(200,
            $"Folder '{folder.folder_name}' and all its files deleted successfully!");
    }

    private static bool IsValidFolderName(string name)
    {
        return name != "." && name != ".." &&
               name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
               !name.Contains('/') && !name.Contains('\\');
    }
}
