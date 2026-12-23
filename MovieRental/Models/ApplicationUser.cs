using Microsoft.AspNetCore.Identity;

namespace MovieRental.Models;

public class ApplicationUser : IdentityUser
{
    public string City { get; set; } = "";

    // Référence logique vers rental.Customers (autre base : aucune clé étrangère possible).
    public int? CustomerId { get; set; }
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";
}
