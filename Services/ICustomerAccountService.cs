using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public interface ICustomerAccountService
{
    Task<Customer> EnsureCustomerForUserAsync(ApplicationUser user);
}

public class CustomerAccountService : ICustomerAccountService
{
    private readonly RentalDbContext _rentalContext;
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomerAccountService(RentalDbContext rentalContext, UserManager<ApplicationUser> userManager)
    {
        _rentalContext = rentalContext;
        _userManager = userManager;
    }

    public async Task<Customer> EnsureCustomerForUserAsync(ApplicationUser user)
    {
        if (user.CustomerId is int customerId)
        {
            var existing = await _rentalContext.Customers.FindAsync(customerId);
            if (existing != null)
                return existing;
        }

        var defaultMembershipId = await _rentalContext.MembershipTypes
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

        _rentalContext.Customers.Add(customer);
        await _rentalContext.SaveChangesAsync();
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