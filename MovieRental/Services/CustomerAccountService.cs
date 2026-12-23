using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;

namespace MovieRental.Services;

// Q8 : création « paresseuse » et idempotente du Customer. Appelée à l'inscription,
// puis de nouveau à la première location si la première tentative a échoué.
public class CustomerAccountService(
    IGenericRepository<Customer> customers,
    IUnitOfWork unitOfWork,
    UserManager<ApplicationUser> userManager) : ICustomerAccountService
{
    private const int StandardMembershipId = 1;

    public async Task<int> EnsureCustomerAsync(ApplicationUser user, string? displayName = null)
    {
        if (user.CustomerId is int existingId && await customers.GetByIdAsync(existingId) is not null)
            return existingId;

        // Le Customer a pu être créé sans que la mise à jour de l'utilisateur aboutisse.
        var customer = await customers.Query().FirstOrDefaultAsync(c => c.UserId == user.Id);

        if (customer is null)
        {
            var name = string.IsNullOrWhiteSpace(displayName) ? user.Email ?? user.UserName! : displayName.Trim();
            customer = new Customer
            {
                Name = name.Length > 100 ? name[..100] : name,
                Email = user.Email,
                UserId = user.Id,
                MembershipTypeId = StandardMembershipId
            };
            await customers.AddAsync(customer);
            await unitOfWork.SaveRentalAsync();
        }

        user.CustomerId = customer.Id;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException("Impossible de lier le client à l'utilisateur.");

        return customer.Id;
    }
}
