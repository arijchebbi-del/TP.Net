using System.ComponentModel.DataAnnotations;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspCoreFirstApp.Areas.Identity.Pages.Account;

public class LoginModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ICustomerAccountService _customerAccountService;

    public LoginModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        ICustomerAccountService customerAccountService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _customerAccountService = customerAccountService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public sealed class InputModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? ReturnUrl;
        if (!ModelState.IsValid)
            return Page();

        var user = await _userManager.FindByEmailAsync(Input.Email);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "E-mail ou mot de passe invalide.");
            return Page();
        }

        var passwordResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            Input.Password,
            lockoutOnFailure: true);
        if (!passwordResult.Succeeded)
        {
            ModelState.AddModelError(
                string.Empty,
                passwordResult.IsLockedOut
                    ? "Ce compte est temporairement verrouillé."
                    : "E-mail ou mot de passe invalide.");
            return Page();
        }

        if (!await _userManager.IsInRoleAsync(user, "Admin"))
        {
            if (!await _roleManager.RoleExistsAsync("Customer"))
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole("Customer"));
                if (!roleResult.Succeeded)
                {
                    AddErrors(roleResult);
                    return Page();
                }
            }

            if (!await _userManager.IsInRoleAsync(user, "Customer"))
            {
                var roleResult = await _userManager.AddToRoleAsync(user, "Customer");
                if (!roleResult.Succeeded)
                {
                    AddErrors(roleResult);
                    return Page();
                }
            }

            await _customerAccountService.EnsureCustomerForUserAsync(user);
        }

        await _signInManager.SignInAsync(user, Input.RememberMe);
        if (!string.IsNullOrWhiteSpace(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            return LocalRedirect(ReturnUrl);

        return RedirectToAction("Index", "Home");
    }

    private void AddErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
    }
}
