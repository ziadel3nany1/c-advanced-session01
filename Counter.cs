using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01
{
    class Counter<T>
    {
        public static int Count = 0;

        public Counter()
        {
            Count++;
        }
    }
}
