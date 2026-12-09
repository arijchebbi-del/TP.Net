namespace AspCoreFirstApp.ViewModels;

public class MovieListItemVm
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string GenreName { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}

public class GenreMovieCountVm
{
    public int GenreId { get; set; }
    public string GenreName { get; set; } = string.Empty;
    public int MovieCount { get; set; }
}

public class MostRentedMovieVm
{
    public int MovieId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int RentalCount { get; set; }
}