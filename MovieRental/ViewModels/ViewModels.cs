using System.ComponentModel.DataAnnotations;
using MovieRental.Models;

namespace MovieRental.ViewModels;

public record MovieListItemVm(string Name, string GenreName, bool IsAvailable);

public record GenreMovieCountVm(int GenreId, string GenreName, int MovieCount);

public record RentalHistoryVm(int RentalId, string MovieTitle, DateTime RentedAt);

public record TopMovieVm(string MovieTitle, int RentalCount);

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
}

public record OperationResult(bool Success, string Message);

public class MovieFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du film est obligatoire.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Nom du film")]
    public string Name { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un genre.")]
    [Display(Name = "Genre")]
    public int GenreId { get; set; }
}

public class MovieIndexViewModel
{
    public PagedResult<Movie> Movies { get; set; } = null!;
    public List<Genre> Genres { get; set; } = new();
    public string? Keyword { get; set; }
    public int? GenreId { get; set; }
    public bool OnlyAvailable { get; set; }
    public string SortOrder { get; set; } = "";
}

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = null!;
    public List<Review> Reviews { get; set; } = new();
    public double AverageRating { get; set; }
    public Review NewReview { get; set; } = new();
}

public class CustomerViewModel
{
    public string Name { get; set; } = "";
    public string? Email { get; set; }
    public string MembershipName { get; set; } = "";
    public int DiscountPercent { get; set; }
}

public class StatisticsViewModel
{
    public List<GenreMovieCountVm> MoviesByGenre { get; set; } = new();
    public List<TopMovieVm> MostRented { get; set; } = new();
    public List<MovieListItemVm> NeverRented { get; set; } = new();
    public double AverageRentalsPerCustomer { get; set; }
    public List<Customer> Customers { get; set; } = new();
    public int? CustomerId { get; set; }
    public List<RentalHistoryVm> LastRentals { get; set; } = new();
}

public record SqlViewModel(string Deferred, string EarlyToList);

public record UserListItemVm(string? Email, string City);
