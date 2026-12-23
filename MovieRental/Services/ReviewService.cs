using MovieRental.Models;
using MovieRental.Repositories;

namespace MovieRental.Services;

public class ReviewService(IReviewRepository reviews) : IReviewService
{
    public Task<List<Review>> GetAllAsync() => reviews.GetAllAsync();

    public Task<Review?> GetByIdAsync(string id) => reviews.GetByIdAsync(id);

    public Task<List<Review>> GetByMovieIdAsync(int movieId) =>
        reviews.GetByMovieIdAsync(movieId);

    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var list = await reviews.GetByMovieIdAsync(movieId);
        return list.Count == 0 ? 0 : list.Average(r => r.Rating);
    }

    public Task CreateAsync(Review review)
    {
        review.Id = null;
        review.CreatedAt = DateTime.UtcNow;
        review.Tags = (review.TagsInput ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return reviews.CreateAsync(review);
    }

    public async Task<bool> UpdateAsync(string id, Review review)
    {
        var existing = await reviews.GetByIdAsync(id);
        if (existing is null)
            return false;

        // Le formulaire ne contient pas ces champs : on conserve les valeurs stockées.
        review.Id = id;
        review.CreatedAt = existing.CreatedAt;
        review.Tags = existing.Tags;
        review.IsSpoiler = existing.IsSpoiler;
        review.Language = existing.Language;

        await reviews.UpdateAsync(id, review);
        return true;
    }

    public Task DeleteAsync(string id) => reviews.DeleteAsync(id);
}
