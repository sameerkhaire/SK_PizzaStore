using BCrypt.Net;
using EPizzaHUb.Core;
using EPizzaHUb.Core.SK_Context;
using EPIZZAHUB.Model;
using EPIZZAHUB.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPIZZAHUB.Repository.Implemenatation
{
    public class UserRepo : GenericRepo<User>, IuserRepo
    {
        public UserRepo(SK_PizzaDBContext sK_PizzaDBContext) : base(sK_PizzaDBContext)
        {
        }

        public bool CreateUser(User user, string Role)
        {
            try
            {
                var role=_dbContext.Roles.Where(x=>x.Name.ToLower().Equals(Role.ToLower())).FirstOrDefault();
                if (user.Roles == null)
                {
                    user.Roles = new List<Role>();
                }
                if (role != null)
                {
                    user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
                    user.Roles.Add(role);
                    _dbContext.Users.Add(user);
                    _dbContext.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                
            }
            return false;
        }

        public UserModel VadlidateUser(string email, string password)
        {
            var user=_dbContext.Users.Include(x=>x.Roles).Where(x=>x.Email.ToLower().Equals(email.ToLower())).FirstOrDefault();
            if (user != null)
            {
                bool isValid = BCrypt.Net.BCrypt.Verify(password,user.Password);
                if (isValid) 
                {
                    UserModel userModel = new UserModel()
                    {
                       Id = user.Id,
                       Name = user.Name,
                       Email=user.Email,
                       PhoneNumber=user.PhoneNumber,
                       Roles= user.Roles.Select(x=>x.Name).ToArray(),
                    };
                    return userModel;
                }
            }
            return null;
        }
    }
}
