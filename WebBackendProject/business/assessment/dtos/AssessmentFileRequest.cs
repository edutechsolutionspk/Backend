namespace WebBackendProject.business.assessment.dtos;

public record AssessmentFileRequest(int schoolId, int classId, int SubjectId, int? folderId = null);
