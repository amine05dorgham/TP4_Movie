using Microsoft.EntityFrameworkCore;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public class CustomerService(
    IGenericRepository<Customer> customers,
    IGenericRepository<MembershipType> memberships,
    IUnitOfWork unitOfWork) : ICustomerService
{
    public Task<List<CustomerViewModel>> GetListAsync() =>
        customers.Query()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerViewModel
            {
                Name = c.Name,
                Email = c.Email,
                MembershipName = c.MembershipType!.Name,
                DiscountPercent = c.MembershipType!.DiscountPercent
            })
            .ToListAsync();

    public Task<List<Customer>> GetAllAsync() =>
        customers.Query().OrderBy(c => c.Name).ToListAsync();

    public Task<List<MembershipType>> GetMembershipTypesAsync() =>
        memberships.Query().OrderBy(m => m.Name).ToListAsync();

    public async Task CreateAsync(Customer customer)
    {
        await customers.AddAsync(customer);
        await unitOfWork.SaveRentalAsync();
    }
}
