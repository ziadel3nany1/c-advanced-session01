using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01
{
    class AnimalShelter <T> where T : Animal
    {
        public void Show(T animal)
        {
            animal.Eat();
        }
    }
}
