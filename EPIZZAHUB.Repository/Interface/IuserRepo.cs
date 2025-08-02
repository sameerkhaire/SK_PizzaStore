using EPizzaHUb.Core;
using EPIZZAHUB.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPIZZAHUB.Repository.Interface
{
    public interface IuserRepo:IGenericRepo<User>
    {
        UserModel VadlidateUser(string email, string password);
        bool CreateUser(User user,string Role);
    }
}
