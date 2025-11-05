using System;

namespace Animal
{
    public class Dog : Animal
    {
        public override List<Animal> findAnimal()
        {
            List<Animal> dogAnimal = new List<Animal>();
            foreach (var animal in allAnimals)
            {
                if (animal is Dog)
                {
                    dogAnimal.Add(animal);
                }
            }
            return dogAnimal;
        }
    }
}
