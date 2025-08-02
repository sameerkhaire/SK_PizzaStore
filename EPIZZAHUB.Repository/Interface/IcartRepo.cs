using EPizzaHUb.Core;
using EPIZZAHUB.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPIZZAHUB.Repository.Interface
{
    public interface IcartRepo:IGenericRepo<Cart>
    {
        Cart GetCart(Guid CartId);
        CartModel GetCartDetails(Guid CartId);
        int DeleteItem(Guid CartId, int ItemId);
        int UpdateQuantity(Guid CartId, int ItemId, int Quantity);
        int UpdateCart(Guid CartId, int UserId);
    }
}
