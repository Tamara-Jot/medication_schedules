using Termini.Servisi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Termini.Servisi
{
    public abstract class BaseServis<T> where T : class
    {
        protected TerminiDBContext _dbContext = new TerminiDBContext();

        public List<T> GetAll()
        {
            return _dbContext.Set<T>().ToList();
        }

        public void Add(T obj)
        {
            _dbContext.Set<T>().Add(obj);
            _dbContext.SaveChanges();
        }

        public T? GetById(int id)
        {
            return _dbContext.Set<T>().Find(id);
        }
    }
}
