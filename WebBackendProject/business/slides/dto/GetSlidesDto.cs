namespace WebBackendProject.business.slides.dto
{
    public record GetSlidesDto(
        int classId,
        int subjectId,
        int? schoolid,
        int? userid
    );
}