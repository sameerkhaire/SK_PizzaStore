using EPizzaHUb.Core;
using EPIZZAHUB.Model;
using EPIZZAHUB.Repository.Implemenatation;
using EPIZZAHUB.Repository.Interface;
using EPIZZAHUB.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPIZZAHUB.Services.Implemenation
{
    public class AuthService : IAuthService
    {
        private readonly IuserRepo _userRepo;
        public AuthService(IuserRepo userRepo) { _userRepo = userRepo; }
        public bool CreateUser(User user, string Role)
        {

            return _userRepo.CreateUser(user, Role);
        }

        public UserModel ValidateUser(string Email, string Password)
        {
           return _userRepo.VadlidateUser(Email, Password);
        }
    }
}
