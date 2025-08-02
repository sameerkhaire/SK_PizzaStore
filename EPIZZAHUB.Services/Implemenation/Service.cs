using EPIZZAHUB.Repository.Interface;
using EPIZZAHUB.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPIZZAHUB.Services.Implemenation
{
    public class Service<T> : IService<T> where T : class
    {
        IGenericRepo<T> _repo;
        public Service(IGenericRepo<T> repo) { _repo = repo; }
        public void Add(T entity)
        {
            _repo.Add(entity);
            _repo.SaveChanges();
        }

        public void Delete(object id)
        {
           _repo.Delete(id);
            _repo.SaveChanges();
        }

        public T Find(int id)
        {
            return _repo.GetById(id);
        }

        public IEnumerable<T> GetAll()
        {
            return _repo.GetAll();
        }

        public void Update(T entity)
        {
            _repo.Update(entity);
            _repo.SaveChanges();
        }
    }
}
