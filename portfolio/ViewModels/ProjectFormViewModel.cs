
using System.ComponentModel.DataAnnotations;

namespace portfolio.ViewModels;

public class ProjectFormViewModel
{
    public long ProjectId { get; set; }

    [Required(ErrorMessage = "Please select a course.")]
    [Range(1, long.MaxValue, ErrorMessage = "Please select a valid course.")]
    public long CourseId { get; set; }

    [Required(ErrorMessage = "Project title is required.")]
    [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [RegularExpression(
        @"^$|^https?://(www\.)?(youtube\.com/watch\?v=|youtu\.be/|youtube\.com/shorts/)[A-Za-z0-9_-]{11}(&.*)?$",
        ErrorMessage = "Please enter a valid YouTube video link.")]
    public string? VideoUrl { get; set; }

    [Display(Name = "Project Image URLs")]
    public string ImageUrls { get; set; } = string.Empty;
}
