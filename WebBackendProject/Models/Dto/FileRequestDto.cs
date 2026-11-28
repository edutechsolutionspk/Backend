namespace WebBackendProject.Models.Dto
{
    public class FileRequestDto
    {
        public int? classId { get; set; }
        public int? UserId { get; set; }
        public int? teacherId { get; set; }
        public int subjectId { get; set; }
        public string module { get; set; }
        public int folderId { get; set; }
        public int schoolId { get; set; }
    }
}
