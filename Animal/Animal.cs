using System;

namespace Animal
{
    public class Animal
    {
        public string Name { get; set; }

        
        public static List<Animal> allAnimals = new List<Animal>();
        
        public virtual List<Animal> findAnimal()
        {
            return new List<Animal>();
        }
    }
}
