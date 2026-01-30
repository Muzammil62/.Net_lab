using Microsoft.AspNetCore.Routing.Constraints;
using System.ComponentModel.DataAnnotations;

namespace register.Models
{
    public class Register
    {
        [Required(ErrorMessage = "Name is required")]
        [RegularExpression(@"^[A-Za-z]+$",
            ErrorMessage = "Name must contain only alphabets")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{6,}$",
            ErrorMessage = "Password must contain at least one uppercaase")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(38, 60,ErrorMessage = "Age must be between 38,60")]

        public int Age { get; set; }
    }
}
