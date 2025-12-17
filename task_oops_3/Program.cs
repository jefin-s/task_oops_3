using System;
using System.Reflection.Metadata;
namespace AnimalDetails
{

    public class Animal
    {
        string name = "Dog";
        int age = 5;
        public void speak()
        {
            Console.WriteLine($"My name is{name} {age} years old");
        }
    }

    public class Dog : Animal
    {
        String breed = "Labrador";

        public void displayDetails()
        {
            Console.WriteLine("Breed: " + breed);
        }
        public void bark()
        {
            Console.WriteLine("Woof Woof");
        }
    }

    public class Cat : Animal
    {
        public void meow()
        {
            Console.WriteLine("Meow Meow");
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            Dog dog = new Dog();
            dog.displayDetails();
            dog.bark();
            dog.speak();
            Cat cat = new Cat();
            cat.meow();

        }
    }
}