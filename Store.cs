using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01
{
    class Store<T> where T : class
    {
        public T Name { get; set; }
    }
}
