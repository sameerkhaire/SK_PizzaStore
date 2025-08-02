using EPizzaHUb.Core;
using EPIZZAHUB.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPIZZAHUB.Services.Interface
{
    public interface IItemService:IService<Item>
    {
        IEnumerable<ItemModel> GetItems();
    }
}
