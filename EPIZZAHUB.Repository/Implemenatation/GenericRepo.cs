using EPizzaHUb.Core.SK_Context;
using EPIZZAHUB.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPIZZAHUB.Repository.Implemenatation
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        public SK_PizzaDBContext _dbContext;
        public GenericRepo(SK_PizzaDBContext sK_PizzaDBContext) { _dbContext = sK_PizzaDBContext; }
        public void Add(T entity)
        {
            _dbContext.Set<T>().Add(entity);
        }

        public void Delete(object Id)
        {
            var data=_dbContext.Set<T>().Find(Id);
            if (data != null) 
            {
                _dbContext.Remove(data);
            }
        }

        public IEnumerable<T> GetAll()
        {
            return _dbContext.Set<T>().ToList();
        }

        public T GetById(int id)
        {
            return _dbContext.Set<T>().Find(id)!;
        }

        public int SaveChanges()
        {
            return _dbContext.SaveChanges();
        }

        public void Update(T entity)
        {
            _dbContext.Update(entity);
        }
    }
}
