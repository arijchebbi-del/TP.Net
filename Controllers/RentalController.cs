using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using AspCoreFirstApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly IRentalService _rentalService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICustomerAccountService _customerAccountService;

    public RentalController(
        IRentalService rentalService,
        UserManager<ApplicationUser> userManager,
        ICustomerAccountService customerAccountService)
    {
        _rentalService = rentalService;
        _userManager = userManager;
        _customerAccountService = customerAccountService;
    }

    // GET /Rental/MesLocations (alias) and /Rental/MyRentals
    [HttpGet("/Rental/MesLocations")]
    [HttpGet("/Rental/MyRentals")]
    [Authorize(Roles = "Customer,Admin")]
    public async Task<IActionResult> MyRentals(CancellationToken ct)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var customer = await _customerAccountService.EnsureCustomerForUserAsync(user);
        var rentals = await _rentalService.GetRentalHistoryAsync(customer.Id, ct);

        return View(rentals);
    }

    // GET /Rental/Details/{id} 
    [HttpGet]
    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        RentalHistoryItemVm? rental;
        if (User.IsInRole("Admin"))
        {
            rental = await _rentalService.GetRentalDetailsAsync(id, ct);
        }
        else
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge();

            var customer = await _customerAccountService.EnsureCustomerForUserAsync(user);
            rental = await _rentalService.GetRentalDetailsForCustomerAsync(id, customer.Id, ct);
        }

        if (rental is null)
            return User.IsInRole("Admin") ? NotFound() : Forbid();

        return View(rental);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _rentalService.GetAllRentalHistoryAsync(ct));
}