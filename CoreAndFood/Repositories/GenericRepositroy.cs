using CoreAndFood.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace CoreAndFood.Repositories
{
    public class GenericRepositroy<T> where T : class, new()
    {
        private readonly Context c;
        public GenericRepositroy(Context context)
        {
            c = context;
        }
        public List<T> TList()
        {
            return c.Set<T>().ToList();
        }
        public void TAdd(T p)
        {
            c.Set<T>().Add(p);
            c.SaveChanges();
        }
        public void TDelete(T p)
        {
            c.Set<T>().Remove(p);
            c.SaveChanges();
        }
        public void TUpdate(T p)
        {
            c.Set<T>().Update(p);
            c.SaveChanges();

        }
        public T TGet(int id)
        {
            return c.Set<T>().Find(id);

        }
        //bu kısımda category ile food kısımllarına entegre ediyoruz
        public List<T> TList(string p)
        {
            if (!string.IsNullOrEmpty(p))
            {
                return c.Set<T>().Include(p).ToList();
            }
            return c.Set<T>().ToList();
        }
        public List<T> List(Expression<Func<T, bool>> filter)
        {   
            return c.Set<T>().Where(filter).ToList();
        }
    }
}

