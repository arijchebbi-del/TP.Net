using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp.Models;

public class Movie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre du film est obligatoire.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Le titre doit contenir entre 2 et 100 caractères.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veuillez sélectionner un genre.")]
    public int GenreId { get; set; }
    [ConcurrencyCheck]
    public bool IsAvailable { get; set; } = true;

    public Genre? Genre { get; set; }
}