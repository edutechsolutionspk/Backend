namespace WebBackendProject.business.edutube.dtos
{
    public record EdutubeSearchDto(
        string? category,
        int? userid,
        int schoolid
    );
}
