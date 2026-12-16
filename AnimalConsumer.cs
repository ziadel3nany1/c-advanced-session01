using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01
{
    class AnimalConsumer :IConsumer<Animal>
    {
        public void Consume(Animal animal)
        {
            Console.WriteLine($"Consume Animal");
        }
    }
}
