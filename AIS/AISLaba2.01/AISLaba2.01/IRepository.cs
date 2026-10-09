using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AISLaba2._01
{
    public interface IRepository<T> where T : Idomain
    {
        List<T> GetAll();
        void Insert(T entity);
        void ClearAll();
    }
}
