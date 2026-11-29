using System.ComponentModel.DataAnnotations;
using static NextUp.Common.ValidationConstants.RegistrationConstants;

namespace NextUp.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [MaxLength(UserNameMaxLength)]
        [Display(Name ="Username")]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match!")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
