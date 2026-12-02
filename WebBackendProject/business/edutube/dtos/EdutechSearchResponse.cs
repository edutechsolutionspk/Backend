namespace WebBackendProject.business.edutube.dtos
{
    public class EdutechSearchResponse
    {
        public bool success { get; set; }
        public List<EdutubeSearch>? videos { get; set; }
        public int totalPages { get; set; }
        public int currentPage { get; set; }
    }

    public class EdutubeSearch
    {
        public int id { get; set; }
        public string title { get; set; }
        public string link { get; set; }
    }
}
