using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01
{
    interface IRepository<T>
    {
        void Add(T item);
        T GetByID(int id);
        
    }
}
