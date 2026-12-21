using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    public class Animal
    {
        public string Name { get; set; }

        public void Eat()
        {
            Console.WriteLine(Name + " is eating");
        }
    }

    public class Dog : Animal
    {
    }

    public class Cat : Animal
    {
    }

    public class Zoo<T> where T : Animal
    {
        public void Feed(T animal)
        {
            animal.Eat();    
        }
    }
    public class Bird : Animal, IPrintable
    {
        public Bird()                     
        {
            Name = "Tweety";
        }

        public void Print()
        {
            Console.WriteLine("Bird: " + Name);
        }
    }
    public class Manager<T> where T : Animal, IPrintable, new()
    {
        public T CreateAndPrint()
        {
            T item = new T();
            Console.WriteLine(item.Name);
            item.Print();
            return item;
        }
    }
    public interface IProducer<out T>
    {
        T Get();                      
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog Get()
        {
            return new Dog { Name = "Rex" };
        }
    }

}