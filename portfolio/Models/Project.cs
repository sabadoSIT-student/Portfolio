
using System.ComponentModel.DataAnnotations;

namespace portfolio.Models;

public class Project
{
    public long ProjectId { get; set; }

    [Required(ErrorMessage = "Please select a course.")]
    public long CourseId { get; set; }

    [Required(ErrorMessage = "Project title is required.")]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [RegularExpression(
        @"^https?://(www\.)?(youtube\.com/watch\?v=|youtu\.be/|youtube\.com/shorts/)[A-Za-z0-9_-]{11}(&.*)?$",
        ErrorMessage = "Enter a valid YouTube video URL.")]
    public string? VideoUrl { get; set; }
}
