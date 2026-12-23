using MovieRental.Models;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface ICustomerService
{
    Task<List<CustomerViewModel>> GetListAsync();
    Task<List<Customer>> GetAllAsync();
    Task<List<MembershipType>> GetMembershipTypesAsync();
    Task CreateAsync(Customer customer);
}
