using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPizzaHUb.Core
{
    public partial class ItemType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<ItemType> Items { get; set; } = new List<ItemType>();
    }
}
