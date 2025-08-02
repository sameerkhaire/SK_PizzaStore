using EPizzaHUb.Core;
using EPIZZAHUB.Model;
using EPIZZAHUB.Repository.Interface;
using EPIZZAHUB.Services.Interface;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPIZZAHUB.Services.Implemenation
{
    public class CartService : Service<Cart>, ICartService
    {
        private readonly IcartRepo _repo;
        private readonly IGenericRepo<CartItem> _cartItem;
        IConfiguration _config;
        public CartService(IcartRepo repo,IGenericRepo<CartItem> cartItem,IConfiguration config) : base(repo)
        {
            _repo = repo;
            _cartItem = cartItem;
            _config = config;
        }

        public Cart AddItem(int UserId, Guid CartId, int ItemId, decimal UnitPrice, int Quantity)
        {
            try
            {
                var cart=_repo.GetCart(CartId);
                if (cart == null)
                {
                    cart = new Cart
                    {
                        UserId = UserId,
                        Id = CartId,
                        CreatedDate = DateTime.Now,
                        IsActive = true,
                    };
                    CartItem cartItem = new CartItem
                    {
                        CartId = CartId,
                        ItemId = ItemId,
                        Quantity = Quantity,
                        UnitPrice = UnitPrice,
                    };
                    cart.CartItems.Add(cartItem);
                    _repo.Add(cart);
                    _cartItem.SaveChanges();
                }
                else
                {
                    var cartItem = cart.CartItems.Where(x => x.ItemId == ItemId).FirstOrDefault();
                    if (cartItem != null)
                    {
                        cartItem.Quantity += Quantity;
                        _cartItem.Update(cartItem);
                        _cartItem.SaveChanges();
                    }
                    else
                    {
                        cartItem = new CartItem
                        {
                            CartId = CartId,
                            ItemId = ItemId,
                            Quantity = Quantity,
                            UnitPrice = UnitPrice
                        };
                        cart.CartItems.Add(cartItem);
                        _cartItem.Update(cartItem);
                        _cartItem.SaveChanges();
                    }
                }
                return cart;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public int DeleteItem(Guid CartId, int ItemId)
        {
            return _repo.DeleteItem(CartId, ItemId);
        }

        public int GetCartCount(Guid CartId)
        {
            var cart= _repo.GetCart(CartId);
            if(cart != null)
            {
                return cart.CartItems.Count();
            }
            return 0;
        }

        public CartModel GetCartDetails(Guid CartId)
        {
            var model=_repo.GetCartDetails(CartId);
            if (model != null)
            {
                decimal subTotal = 0;
                foreach (var item in model.Items)
                {
                    item.Total=item.UnitPrice * item.Quantity;
                    subTotal += item.Total;
                }
                model.Total=subTotal;
                model.Tax = (subTotal * Convert.ToDecimal(_config["Tax:GST"])) / 100;
                model.GrandTotal=model.Total+model.Tax;
            }
            return model;
        }

        public int UpdateCart(Guid CartId, int UserId)
        {
            return _repo.UpdateCart(CartId, UserId);
        }

        public int UpdateQuantity(Guid CartId, int ItemId, int Quantity)
        {
            return _repo.UpdateQuantity(CartId, ItemId, Quantity);
        }
    }
}
