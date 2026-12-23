using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MovieRental.Models;

namespace MovieRental.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewRepository(IOptions<ReviewSettings> settings)
    {
        var mongo = settings.Value;
        _reviews = new MongoClient(mongo.ConnectionString)
            .GetDatabase(mongo.DatabaseName)
            .GetCollection<Review>(mongo.ReviewsCollectionName);
    }

    public Task<List<Review>> GetAllAsync() =>
        _reviews.Find(_ => true).SortByDescending(r => r.CreatedAt).ToListAsync();

    public async Task<Review?> GetByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        return await _reviews.Find(r => r.Id == id).FirstOrDefaultAsync();
    }

    public Task<List<Review>> GetByMovieIdAsync(int movieId) =>
        _reviews.Find(r => r.MovieId == movieId)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync();

    public Task CreateAsync(Review review) => _reviews.InsertOneAsync(review);

    public Task UpdateAsync(string id, Review review) =>
        _reviews.ReplaceOneAsync(r => r.Id == id, review);

    public Task DeleteAsync(string id) => _reviews.DeleteOneAsync(r => r.Id == id);
}
