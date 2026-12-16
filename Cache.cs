using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01
{
    class Cache<TKey, TValue>
    {
        TKey[] keys;
        TValue[] values;

        public Cache(int keySize, int valueSize)
        {
            keys = new TKey[keySize];
            values = new TValue[valueSize];
        }
        int count = 0;

        public void Add(TKey key, TValue value)
        {
            keys[count] = key;
            values[count] = value;
            count++;
        }
        public TValue Get(TKey key)
        {
            for(int i = 0; i < count; i++)
            {
                if (Equals(keys[i], key))
                    return values[i];
            }
            return default(TValue);
        }
        public bool Contains(TKey key)
        {
            for (int i = 0; i < count; i++)
            {
                if (Equals(keys[i], key))
                    return true;
            }
            return false;

        }
        public void Remove(TKey key)
        {
            for (int i = 0; i < count; i++)
            {
                if (Equals(keys[i], key))
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        keys[j] = keys[j + 1];
                        values[j] = values[j + 1];
                    }

                    count--;
                    break;
                }

            }
        }

    }
}
