using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AspCoreFirstApp.Models;

public class CustomerCreateViewModel
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    public string? Email { get; set; }

    [Display(Name = "Type d'abonnement")]
    [Range(1, int.MaxValue, ErrorMessage = "Sélectionnez un type d'abonnement.")]
    public int MembershipTypeId { get; set; }

    public IEnumerable<SelectListItem> MembershipTypes { get; set; } =
        Enumerable.Empty<SelectListItem>();
}
