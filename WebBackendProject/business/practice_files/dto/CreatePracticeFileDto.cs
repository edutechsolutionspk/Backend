namespace WebBackendProject.business.practice_files.dto;
public record CreatePracticeFileDto
(
    int classId,
    int subjectId,
    int schoolId,
    IFormFile file,
    string fileName,
    int? currentChunk,
    int? totalChunks,
    string? fileid,
    int masterId,
    int? folderId = null
);
