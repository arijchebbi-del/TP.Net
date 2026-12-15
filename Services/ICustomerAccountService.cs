using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public interface ICustomerAccountService
{
    Task<Customer> EnsureCustomerForUserAsync(ApplicationUser user);
}

public class CustomerAccountService : ICustomerAccountService
{
    private readonly IGenericRepository<Customer, RentalDbContext> _customerRepository;
    private readonly IGenericRepository<MembershipType, RentalDbContext> _membershipTypeRepository;
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomerAccountService(
        IGenericRepository<Customer, RentalDbContext> customerRepository,
        IGenericRepository<MembershipType, RentalDbContext> membershipTypeRepository,
        UserManager<ApplicationUser> userManager)
    {
        _customerRepository = customerRepository;
        _membershipTypeRepository = membershipTypeRepository;
        _userManager = userManager;
    }

    public async Task<Customer> EnsureCustomerForUserAsync(ApplicationUser user)
    {
        if (user.CustomerId is int customerId)
        {
            var existing = await _customerRepository.GetByIdAsync(customerId);
            if (existing != null)
                return existing;
        }

        var defaultMembershipId = await _membershipTypeRepository.Query()
            .AsNoTracking()
            .OrderBy(m => m.DiscountPercent)
            .Select(m => m.Id)
            .FirstOrDefaultAsync();

        var email = user.Email ?? user.UserName ?? "client@movierental.local";
        var customer = new Customer
        {
            Name = email,
            Email = email,
            MembershipTypeId = defaultMembershipId
        };

        await _customerRepository.AddAsync(customer);
        await _customerRepository.SaveChangesAsync();
        user.CustomerId = customer.Id;
        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            var errors = string.Join(", ", updateResult.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Impossible d'associer le profil client au compte : {errors}");
        }

        return customer;
    }
}