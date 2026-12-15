using AspCoreFirstApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AspCoreFirstApp.Services;

public interface ICustomerService
{
    Task<List<CustomerIndexViewModel>> GetCustomersAsync(CancellationToken ct = default);
    Task<List<SelectListItem>> GetMembershipTypeOptionsAsync(CancellationToken ct = default);
    Task CreateCustomerAsync(string name, string? email, int membershipTypeId, CancellationToken ct = default);
}
