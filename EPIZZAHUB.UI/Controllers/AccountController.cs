using EPizzaHUb.Core;
using EPIZZAHUB.Model;
using EPIZZAHUB.Services.Interface;
using EPIZZAHUB.UI.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using System.Text.Json;

namespace EPIZZAHUB.UI.Controllers
{
    public class AccountController : BaseController
    {
        private readonly IAuthService _authservice;
        private readonly IService<Role> _roleService;
        public AccountController(IAuthService authService,IService<Role> rolservice)
        {
            _authservice = authService;
            _roleService = rolservice;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(LoginViewModel loginViewModel,string returnUrl)
        {
            if (ModelState.IsValid)
            {
                var user = _authservice.ValidateUser(loginViewModel.Email,loginViewModel.Password);
                if (user != null)
                {
                    GenerateTicket(user);
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else if (user.Roles.Contains("Admin"))
                    {
                        return RedirectToAction("Index", "Home", new { area = "Admin" });
                    }
                    else if (user.Roles.Contains("User"))
                    {
                        return RedirectToAction("Index","Home",new {area="User"});
                    }

                }
                else
                {
                    ModelState.AddModelError("", "Invalid Credentials");
                }
            }
            return View();
            
        }

        private void GenerateTicket(UserModel userModel)
        {
            string strData= JsonSerializer.Serialize(userModel);
            var claim = new List<Claim>() {
             new Claim(ClaimTypes.UserData, strData),
             new Claim(ClaimTypes.Email,userModel.Email),
             new Claim(ClaimTypes.Role,string.Join(",",userModel.Roles))
            };
            var identity=new ClaimsIdentity(claim,CookieAuthenticationDefaults.AuthenticationScheme);
            var principal=new ClaimsPrincipal(identity);
            var properties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTime.UtcNow.AddMinutes(60)
            };
            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,principal,properties);
        }
        public IActionResult LogOut()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
        public IActionResult UnAuthorize()
        {
            return View();
        }
        public IActionResult SignUp()
        {
            var roles = _roleService.GetAll().Select(r => new SelectListItem
            {
                Value = r.Name, 
                Text = r.Name   
            }).ToList();
            var signUp = new SignUpViewModel
            {
                Roles = roles
            };
            return View(signUp);
        }
        [HttpPost]
        public IActionResult SignUp(SignUpViewModel signUpViewModel)
        {
            if (ModelState.IsValid)
            {
                var roles = signUpViewModel.SelectedRoleName;
                User user = new User
                {
                    Name = signUpViewModel.Name,
                    Password = signUpViewModel.Password,
                    Email = signUpViewModel.Email,
                    PhoneNumber = signUpViewModel.PhoneNumber,
                    CreatedDate = DateTime.UtcNow
                };
                var data = _authservice.CreateUser(user, roles);
                if (data)
                {
                  return RedirectToAction("Index", "Account"); ;

                }
                else
                {
                    return View();
                }
            }
            return View();
        }
       
    }
}
