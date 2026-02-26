using System;

namespace GenericAnimalClass
{
    // Generic class
    class Animal<T>
    {
        private T data;   // generic field

        // constructor
        public Animal(T value)
        {
            data = value;
        }

        // getAnimal method
        public T getAnimal()
        {
            return data;
        }
    }

    class Program
    {
        static void Main()
        {
            // Create objects using the generic class

            Animal<string> animalName = new Animal<string>("Snow Leopard");
            Animal<string> animalHabitat = new Animal<string>("Mountainous regions of Central and South Asia");
            Animal<bool> endangered = new Animal<bool>(true);
            Animal<bool> extinct = new Animal<bool>(false);
            Animal<int> averageLifespan = new Animal<int>(15);

            // Display values using getAnimal()
            Console.WriteLine("Animal Information");
            Console.WriteLine("Name: " + animalName.getAnimal());
            Console.WriteLine("Habitat: " + animalHabitat.getAnimal());
            Console.WriteLine("Endangered: " + endangered.getAnimal());
            Console.WriteLine("Extinct: " + extinct.getAnimal());
            Console.WriteLine("Average Lifespan: " + averageLifespan.getAnimal() + " years");
        }
    }
}
