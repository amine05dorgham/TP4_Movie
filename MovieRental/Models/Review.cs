using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MovieRental.Models;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;


public class Review
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public int MovieId { get; set; }

    [Required]
    public string CustomerName { get; set; } = "";

    [Range(1, 5, ErrorMessage = "La note doit être comprise entre 1 et 5.")]
    public int Rating { get; set; }

    [Required]
    [StringLength(1000)]
    public string Comment { get; set; } = "";

    public List<string> Tags { get; set; } = new();

    public bool? IsSpoiler { get; set; }

    public string? Language { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Champ destiné au formulaire MVC, pas à MongoDB.
    [BsonIgnore]
    public string? TagsInput { get; set; }
}