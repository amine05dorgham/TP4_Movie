using MovieRental.Models;

namespace MovieRental.Services;

public interface ICustomerAccountService
{
    // Renvoie l'identifiant du Customer lié à l'utilisateur, en le créant s'il manque.
    Task<int> EnsureCustomerAsync(ApplicationUser user, string? displayName = null);
}
