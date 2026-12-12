using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AspCoreFirstApp.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;
    public int? CustomerId { get; set; }
}