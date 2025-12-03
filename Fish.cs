using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace IAnimal.cs
{
    class Fish
    { 
        public Fish() { }
    
        public void Walk()
        {
            Console.WriteLine("Fish cannot walk, it swims.");
        }

        public void Eat()
        {
            Console.WriteLine("Fish is eating algae.");
        }

        public void Sleep()
        {
            Console.WriteLine("Fish is sleeping with open eyes.");
        }

        public void Sound()
        {
            Console.WriteLine("Fish makes no sound.");
        }
    }
}

