using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp.Controllers;

[Authorize(Roles = "Admin")]
public class CustomerController : Controller
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService) => _customerService = customerService;

    [HttpGet]
    public async Task<IActionResult> Index()
        => View(await _customerService.GetCustomersAsync());

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(new CustomerCreateViewModel
        {
            MembershipTypes = await _customerService.GetMembershipTypeOptionsAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.MembershipTypes = await _customerService.GetMembershipTypeOptionsAsync();

            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return View(model);
        }

        await _customerService.CreateCustomerAsync(
            model.Name,
            model.Email,
            model.MembershipTypeId);
        return RedirectToAction(nameof(Index));
    }
}
