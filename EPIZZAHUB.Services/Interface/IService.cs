using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPIZZAHUB.Services.Interface
{
    public interface IService<T>where T : class
    {
        IEnumerable<T> GetAll();
        T Find(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(object id);
    }
}
