namespace WebBackendProject.business.assessment.dtos
{
    public record CreateAssessmentFileDto(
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
}
