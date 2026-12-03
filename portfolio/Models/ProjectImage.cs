
using System.ComponentModel.DataAnnotations;

namespace portfolio.Models;

public class ProjectImage
{
    public long ImageId { get; set; }

    [Required]
    public long ProjectId { get; set; }

    [Required(ErrorMessage = "Image URL is required.")]
    [Url(ErrorMessage = "Enter a valid image URL.")]
    public string ImageUrl { get; set; } = string.Empty;
}
