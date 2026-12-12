using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Controllers;

[Authorize(Roles = "Admin")]
public class CustomerController : Controller
{
    private readonly RentalDbContext _db;

    public CustomerController(RentalDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var query = _db.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerIndexViewModel
            {
                Name = c.Name,
                Email = c.Email,
                MembershipTypeName = c.MembershipType != null
                    ? c.MembershipType.Name
                    : string.Empty,
                DiscountPercent = c.MembershipType != null
                    ? c.MembershipType.DiscountPercent
                    : 0
            });

        Console.WriteLine(query.ToQueryString()); 

        var customers = await query.ToListAsync();
        return View(customers);
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(await BuildCreateViewModelAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.MembershipTypes = await GetMembershipTypeOptionsAsync();

            //collection dess erreuurs
            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return View(model);
        }

        var customer = new Customer
        {
            Name = model.Name,
            Email = model.Email,
            MembershipTypeId = model.MembershipTypeId
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    private async Task<CustomerCreateViewModel> BuildCreateViewModelAsync()
    {
        return new CustomerCreateViewModel
        {
            MembershipTypes = await GetMembershipTypeOptionsAsync()
        };
    }

    private async Task<List<SelectListItem>> GetMembershipTypeOptionsAsync()
    {
        return await _db.MembershipTypes
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .Select(m => new SelectListItem
            {
                Value = m.Id.ToString(),
                Text = $"{m.Name} ({m.DiscountPercent} %)"
            })
            .ToListAsync();
    }
}
