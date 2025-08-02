using EPizzaHUb.Core;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace EPIZZAHUB.UI.Models
{
    public class SignUpViewModel
    {
        [Required(ErrorMessage ="Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Phone Number is required.")]
        public string PhoneNumber { get; set; }
        public string SelectedRoleName { get; set; }
        public List<SelectListItem>? Roles { get; set; }=new List<SelectListItem>();



    }
}
