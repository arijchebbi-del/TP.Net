using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp.Models;

public class ReviewCreateViewModel
{
    public int MovieId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(2000)]
    public string? Comment { get; set; }

    public string? Tags { get; set; }
}
