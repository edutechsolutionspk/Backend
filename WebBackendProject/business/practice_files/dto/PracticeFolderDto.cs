using System.Text.Json.Serialization;

namespace WebBackendProject.business.practice_files.dto;

public class PracticeFolderDto
{
    [JsonPropertyName("folder_name")]
    public string folder_name { get; set; } = string.Empty;

    [JsonPropertyName("school_id")]
    public int school_id { get; set; }

    [JsonPropertyName("class_id")]
    public int class_id { get; set; }

    [JsonPropertyName("subject_id")]
    public int subject_id { get; set; }

    [JsonPropertyName("master_id")]
    public int master_id { get; set; }
}
