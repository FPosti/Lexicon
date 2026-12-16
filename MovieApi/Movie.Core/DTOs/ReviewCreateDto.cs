using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs;

public class ReviewCreateDto
{
    [Required]
    [StringLength(50)]
    public string ReviewerName { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Comment { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; }
}
