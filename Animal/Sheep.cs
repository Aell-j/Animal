using System;

namespace Animal
{
    public class Sheep : Animal
    {
        public override List<Animal> findAnimal()
        {
            List<Animal> sheepAnimal = new List<Animal>();
            foreach (var animal in allAnimals)
            {
                if (animal is Sheep)
                {
                    sheepAnimal.Add(animal);
                }
            }
            return sheepAnimal;
        }
    }
}
