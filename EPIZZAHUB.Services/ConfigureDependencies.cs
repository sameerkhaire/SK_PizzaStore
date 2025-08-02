using EPizzaHUb.Core;
using EPizzaHUb.Core.SK_Context;
using EPIZZAHUB.Repository.Implemenatation;
using EPIZZAHUB.Repository.Interface;
using EPIZZAHUB.Services.Implemenation;
using EPIZZAHUB.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPIZZAHUB.Services
{
    public class ConfigureDependencies
    {
        public static void RegisterService(IServiceCollection service, IConfiguration configuration)
        {
            service.AddDbContext<SK_PizzaDBContext>(o =>
            {
                o.UseSqlServer(configuration.GetConnectionString("data"));
            });
            service.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));
            service.AddScoped<IGenericRepo<Item>, GenericRepo<Item>>();
            service.AddScoped<IGenericRepo<CartItem>,GenericRepo<CartItem>>();
            service.AddScoped<IuserRepo, UserRepo>();
            service.AddScoped<IcartRepo, CartRepo>();
            service.AddScoped<IAuthService, AuthService>();
            service.AddScoped<ICartService, CartService>();
            service.AddScoped<IItemService, ItemService>();
            service.AddScoped<IService<Role>,Service<Role>>();
            service.AddScoped<IService<Item>, Service<Item>>();
            service.AddScoped(typeof(IService<>), typeof(Service<>));

        }
    }
}
