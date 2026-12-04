namespace WebBackendProject.business.slides.dto
{
    public record SlidesCreateDto(
        int classId,
        string link,
        string fileName,
        int subjectId,
        int schoolId
    );
}
