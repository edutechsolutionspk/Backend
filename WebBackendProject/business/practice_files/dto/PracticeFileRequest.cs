namespace WebBackendProject.business.practice_files.dto;

public record PracticeFileRequest(int schoolId, int classId, int SubjectId, int? folderId = null);
