using System.ComponentModel.DataAnnotations;

namespace MiniEcommerce.ViewModels
{
   public class RegisterViewModel
   {
      [Required]
      [Display(Name = "Nombre de usuario")]
      public string Username { get; set; }

      [Required]
      [EmailAddress]
      [Display(Name = "Email")]
      public string Email { get; set; }

      [Required]
      [DataType(DataType.Password)]
      [Display(Name = "Contraseña")]
      [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
      public string Password { get; set; }

      [Required]
      [Display(Name = "Confirmar contraseña")]
      [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
      public string ConfirmPassword { get; set; }
   }
}