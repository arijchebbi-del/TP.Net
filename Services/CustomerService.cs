using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer, RentalDbContext> _customerRepository;
    private readonly IGenericRepository<MembershipType, RentalDbContext> _membershipTypeRepository;

    public CustomerService(
        IGenericRepository<Customer, RentalDbContext> customerRepository,
        IGenericRepository<MembershipType, RentalDbContext> membershipTypeRepository)
    {
        _customerRepository = customerRepository;
        _membershipTypeRepository = membershipTypeRepository;
    }

    public Task<List<CustomerIndexViewModel>> GetCustomersAsync(CancellationToken ct = default)
        => _customerRepository.Query()
            .AsNoTracking()
            .OrderBy(customer => customer.Name)
            .Select(customer => new CustomerIndexViewModel
            {
                Name = customer.Name,
                Email = customer.Email,
                MembershipTypeName = customer.MembershipType != null
                    ? customer.MembershipType.Name
                    : string.Empty,
                DiscountPercent = customer.MembershipType != null
                    ? customer.MembershipType.DiscountPercent
                    : 0
            })
            .ToListAsync(ct);

    public Task<List<SelectListItem>> GetMembershipTypeOptionsAsync(CancellationToken ct = default)
        => _membershipTypeRepository.Query()
            .AsNoTracking()
            .OrderBy(membershipType => membershipType.Name)
            .Select(membershipType => new SelectListItem
            {
                Value = membershipType.Id.ToString(),
                Text = $"{membershipType.Name} ({membershipType.DiscountPercent} %)"
            })
            .ToListAsync(ct);

    public async Task CreateCustomerAsync(
        string name,
        string? email,
        int membershipTypeId,
        CancellationToken ct = default)
    {
        await _customerRepository.AddAsync(new Customer
        {
            Name = name,
            Email = email,
            MembershipTypeId = membershipTypeId
        }, ct);
        await _customerRepository.SaveChangesAsync(ct);
    }
}
