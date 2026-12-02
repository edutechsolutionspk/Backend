namespace WebBackendProject.business.edutube.dtos
{
    public record UploadEdutubeRequest(
    string title,
    string link,
    string category,
    int school_id,
    int added_by,
    bool isAdmin
    );
}
