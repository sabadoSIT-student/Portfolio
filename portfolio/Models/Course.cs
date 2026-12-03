
using System.ComponentModel.DataAnnotations;

namespace portfolio.Models;

public class Course
{
    public long CourseId { get; set; }

    [Required(ErrorMessage = "Course code is required.")]
    [StringLength(20)]
    [RegularExpression(@"^[A-Z0-9_-]{2,20}$",
        ErrorMessage = "Use 2-20 uppercase letters, numbers, - or _.")]
    public string CourseCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course name is required.")]
    [StringLength(100)]
    public string CourseName { get; set; } = string.Empty;

    public string? Description { get; set; }
}

