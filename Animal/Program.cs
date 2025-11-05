using System;

namespace Animal
{
    public class Program
    {
        static public void Main()
        {
            Cat cat1 = new Cat() { Name = "Барсик" };
            Cat cat2 = new Cat() { Name = "Черныш" };

            Animal.allAnimals.Add(cat1);
            Animal.allAnimals.Add(cat2);

            Dog dog1 = new Dog() { Name = "Бобик" };
            Dog dog2 = new Dog() {Name = "Шарик"};

            Animal.allAnimals.Add(dog1);
            Animal.allAnimals.Add(dog2);

            Sheep sheep1 = new Sheep() { Name = "Облачко" };
            Sheep sheep2 = new Sheep() { Name = "Овца" };

            Animal.allAnimals.Add(sheep1);
            Animal.allAnimals.Add(sheep2);

            List<Animal> cats = cat1.findAnimal();

            Console.WriteLine("Ищу котов...");
            foreach (Animal c in cats)
            {
                Console.WriteLine(c.Name);
            }
        }
    }
}