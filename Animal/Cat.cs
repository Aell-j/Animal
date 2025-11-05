using System;

namespace Animal
{
    public class Cat : Animal
    {
        public override List<Animal> findAnimal()
        {
            List<Animal> catAnimal = new List<Animal>();
            foreach (var animal in allAnimals)
            {
                if (animal is Cat)
                {
                    catAnimal.Add(animal);
                }
            }
            return catAnimal;
        }
    }
}
