using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session01
{
    class Cat : Animal , IPrintable
    {
        public Cat() { } 
        public override void Eat()
        {
            Console.WriteLine("Cat Eating");
        }
        public void Print()
        {
            Console.WriteLine("Cat");
        }
        
    }
}
