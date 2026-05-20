using System.ComponentModel.DataAnnotations;

namespace AMJN_JSS.Models.DTOs.ViewModels
{
    public class RegisterViewModel
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public int JamaatId { get; set; }

        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }
}
