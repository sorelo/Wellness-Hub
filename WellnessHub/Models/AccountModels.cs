using System.ComponentModel.DataAnnotations;
using WellnessHub.Infrastructure;

namespace WellnessHub.Models;

public class LoginModel
{
    [Required(ErrorMessage = "Introduceți adresa de email.")]
    [EmailAddress(ErrorMessage = "Adresă de email invalidă.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Introduceți parola.")]
    [DataType(DataType.Password)]
    [Display(Name = "Parolă")]
    public string Password { get; set; } = "";

    [Display(Name = "Ține-mă minte")]
    public bool RememberMe { get; set; } = true;

    public string? ReturnUrl { get; set; }
}

public class RegisterModel
{
    [Required(ErrorMessage = "Introduceți numele.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Numele trebuie să aibă între 2 și 100 de caractere.")]
    [Display(Name = "Nume")]
    public string DisplayName { get; set; } = "";

    [Required(ErrorMessage = "Introduceți adresa de email.")]
    [EmailAddress(ErrorMessage = "Adresă de email invalidă.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Introduceți parola.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Parola trebuie să aibă minim 6 caractere.")]
    [DataType(DataType.Password)]
    [Display(Name = "Parolă")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Confirmați parola.")]
    [Compare(nameof(Password), ErrorMessage = "Parolele nu coincid.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmă parola")]
    public string ConfirmPassword { get; set; } = "";

    [MustBeTrue(ErrorMessage = "Trebuie să acceptați Termenii și condițiile și Politica de confidențialitate.")]
    [Display(Name = "Accept Termenii și condițiile și Politica de confidențialitate")]
    public bool AcceptTerms { get; set; }
}

public class ChangePasswordModel
{
    [Required(ErrorMessage = "Introduceți parola curentă.")]
    [DataType(DataType.Password)]
    [Display(Name = "Parola curentă")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "Introduceți parola nouă.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Parola trebuie să aibă minim 6 caractere.")]
    [DataType(DataType.Password)]
    [Display(Name = "Parola nouă")]
    public string NewPassword { get; set; } = "";

    [Compare(nameof(NewPassword), ErrorMessage = "Parolele nu coincid.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmă parola nouă")]
    public string ConfirmPassword { get; set; } = "";
}
