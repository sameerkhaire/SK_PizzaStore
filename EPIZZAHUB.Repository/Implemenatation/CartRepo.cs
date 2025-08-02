using EPizzaHUb.Core;
using EPizzaHUb.Core.SK_Context;
using EPIZZAHUB.Model;
using EPIZZAHUB.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPIZZAHUB.Repository.Implemenatation
{
    public class CartRepo : GenericRepo<Cart>, IcartRepo
    {
        public CartRepo(SK_PizzaDBContext sK_PizzaDBContext) : base(sK_PizzaDBContext)
        {
        }

        public int DeleteItem(Guid CartId, int ItemId)
        {
            var item = _dbContext.CartItems.Where(x => x.CartId == CartId && x.ItemId == ItemId).FirstOrDefault();
            if (item != null)
            {
                _dbContext.CartItems.Remove(item);
                return _dbContext.SaveChanges();
            }
            return 0;
        }

        public Cart GetCart(Guid CartId)
        {
            return _dbContext.Carts.Include(x => x.CartItems).Where(x => x.Id == CartId).FirstOrDefault()!;
        }

        public CartModel GetCartDetails(Guid CartId)
        {
            var model = _dbContext.Carts
                .Where(x => x.Id == CartId && x.IsActive).Select(x => new CartModel
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    CreatedDate = x.CreatedDate,
                    Items = (from item in _dbContext.Items
                             join cartitem in _dbContext.CartItems
                             on item.Id equals cartitem.ItemId
                             where cartitem.CartId == CartId
                             select new ItemModel
                             {
                                 Id = item.Id,
                                 Name = item.Name,
                                 Description = item.Description,
                                 UnitPrice = item.UnitPrice,
                                 Quantity = cartitem.Quantity,
                                 Total = item.UnitPrice * cartitem.Quantity,
                                 ImageUrl = item.ImageUrl
                             }).ToList()
                }).FirstOrDefault();
            return model;
        }

        public int UpdateCart(Guid CartId, int UserId)
        {
            var cart = _dbContext.Carts.Where(x => x.Id == CartId).FirstOrDefault();
            if (cart != null)
            {
                cart.UserId = UserId;
                return _dbContext.SaveChanges();
            }
            return 0;
        }


        public int UpdateQuantity(Guid CartId, int ItemId, int Quantity)
        {
            var cart=_dbContext.Carts.Where(x=>x.Id == CartId).FirstOrDefault();
            if (cart != null)
            {
                var item = _dbContext.CartItems.Where(x => x.CartId == CartId && x.ItemId == ItemId).FirstOrDefault();
                if (item != null)
                {
                    item.Quantity = Quantity;
                    return _dbContext.SaveChanges();
                }
            }
            return 0;
        }
    }
}
