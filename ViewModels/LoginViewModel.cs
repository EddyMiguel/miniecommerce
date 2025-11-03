using System.ComponentModel.DataAnnotations;

namespace MiniEcommerce.ViewModels
{
   public class LoginViewModel
   {
      [Required]
      [EmailAddress]
      [Display(Name = "Email")]
      public string Email { get; set; }

      [Required]
      [DataType(DataType.Password)]
      [Display(Name = "Contraseña")]
      public string Password { get; set; }
   }
}