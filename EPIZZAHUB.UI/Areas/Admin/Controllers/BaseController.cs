using EPIZZAHUB.Model;
using EPIZZAHUB.UI.Helper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace EPIZZAHUB.UI.Areas.Admin.Controllers
{
    [CustomAuthorize(Roles = "Admin")]
    [Area("Admin")]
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
