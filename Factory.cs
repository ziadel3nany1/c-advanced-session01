using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01
{
    class Factory <T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
}
