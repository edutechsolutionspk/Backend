namespace WebBackendProject.Models.Dto
{
    public class FolderRequestDto
    {
        public int? classId { get; set; }
        public int? UserId { get; set; }
        public int subjectId { get; set; }
        public string module { get; set; }
        public int schoolId { get; set; }
    }
}
