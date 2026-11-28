using System;

namespace WebBackendProject.Models;

public class slides
{
	public int Id { get; set; }

	public string PublicId { get; set; }

	public string Name { get; set; }

	public string SlideLink { get; set; }

	public int ClassId { get; set; }

	public int SubjectId { get; set; }

	public int schoolId { get; set; }

	public DateTime UploadDate { get; set; }
}
