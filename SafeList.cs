using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01
{
    class SafeList<T> 
    {
        private T[] items;
        int count = 0;
        public SafeList(int size)
        {
            items = new T[size];
        }
        public void Add(T item)
        {
            if(count < items.Length)
            {
                items[count++] = item;
            }
        } 
        public T Get(int index)
        {
            if (index < 0 || index >= count)
                return default(T);
            return items[index];
        }
    }
}
