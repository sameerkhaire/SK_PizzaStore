using EPizzaHUb.Core;
using EPIZZAHUB.Model;
using EPIZZAHUB.Repository.Interface;
using EPIZZAHUB.Services.Interface;

namespace EPIZZAHUB.Services.Implemenation
{
    public class ItemService : Service<Item>, IItemService
    {
        IGenericRepo<Item> _repo;
        public ItemService(IGenericRepo<Item> itemRepo):base(itemRepo)
        {
            _repo = itemRepo;
        }
        public IEnumerable<ItemModel> GetItems()
        {
            var data = _repo.GetAll().Select(x => new ItemModel
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                UnitPrice = x.UnitPrice,
                ImageUrl = x.ImageUrl,
            });
            return data;
        }
    }
}
