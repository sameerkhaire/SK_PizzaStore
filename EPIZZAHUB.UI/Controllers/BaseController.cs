using EPIZZAHUB.Model;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace EPIZZAHUB.UI.Controllers
{
    public class BaseController : Controller
    {
        public UserModel CurrentUser
        {
            get
            {
                if (User.Claims.Count() > 0)
                {
                    string UserData = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.UserData).Value;
                    return JsonSerializer.Deserialize<UserModel>(UserData);
                }
                return null;
            }
        }
    }
}
